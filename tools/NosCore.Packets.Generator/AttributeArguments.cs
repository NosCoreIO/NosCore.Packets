//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace NosCore.Packets.Generator
{
    // The arguments a packet attribute's own constructor receives, followed through the constructors of an attribute
    // derived from it (CommandPacketHeader("$ban", ...) : PacketHeaderAttribute(identification, Scope.InGame)). Only a
    // constant or a constructor parameter passed straight on can be followed; anything else is refused.
    internal static class AttributeArguments
    {
        [ThreadStatic]
        public static Compilation? Compilation;

        public static Dictionary<string, object?> Of(AttributeData attribute, params string[] attributeNames)
        {
            var constructor = attribute.AttributeConstructor
                ?? throw new UnreadableAttributeException($"{attribute.AttributeClass?.ToDisplayString()} has no constructor the generator can bind");
            var values = new Dictionary<string, object?>();
            for (var i = 0; i < constructor.Parameters.Length && i < attribute.ConstructorArguments.Length; i++)
            {
                values[constructor.Parameters[i].Name] = Value(attribute.ConstructorArguments[i]);
            }

            while (!attributeNames.Contains(Symbols.MetadataName(constructor.ContainingType)))
            {
                (constructor, values) = Base(constructor, values);
            }

            foreach (var parameter in constructor.Parameters.Where(p => !values.ContainsKey(p.Name) && p.HasExplicitDefaultValue))
            {
                values[parameter.Name] = parameter.ExplicitDefaultValue;
            }

            return values;
        }

        private static object? Value(TypedConstant constant) => constant.Kind == TypedConstantKind.Array ? null : constant.Value;

        private static (IMethodSymbol Constructor, Dictionary<string, object?> Values) Base(IMethodSymbol constructor, Dictionary<string, object?> values)
        {
            var type = constructor.ContainingType.ToDisplayString();
            var syntax = constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            ArgumentListSyntax? arguments;
            switch (syntax)
            {
                case ConstructorDeclarationSyntax declared:
                    if (declared.Body is { Statements.Count: > 0 } || declared.ExpressionBody != null)
                    {
                        throw new UnreadableAttributeException($"the constructor of {type} has a body that may change what it passes on");
                    }

                    arguments = declared.Initializer?.ArgumentList;
                    break;
                case TypeDeclarationSyntax primary:
                    arguments = primary.BaseList?.Types.OfType<PrimaryConstructorBaseTypeSyntax>().FirstOrDefault()?.ArgumentList;
                    break;
                default:
                    throw new UnreadableAttributeException($"the constructor of {type} is not in this compilation");
            }

            if (arguments == null || Compilation == null)
            {
                throw new UnreadableAttributeException($"the constructor of {type} passes nothing to its base");
            }

            var model = Compilation.GetSemanticModel(arguments.SyntaxTree);
            if (model.GetSymbolInfo(arguments.Parent!).Symbol is not IMethodSymbol baseConstructor)
            {
                throw new UnreadableAttributeException($"the base constructor {type} calls cannot be bound");
            }

            var passed = new Dictionary<string, object?>();
            for (var position = 0; position < arguments.Arguments.Count; position++)
            {
                var argument = arguments.Arguments[position];
                var parameter = argument.NameColon != null
                    ? baseConstructor.Parameters.FirstOrDefault(p => p.Name == argument.NameColon.Name.Identifier.ValueText)
                    : position < baseConstructor.Parameters.Length ? baseConstructor.Parameters[position] : null;
                if (parameter == null)
                {
                    throw new UnreadableAttributeException($"an argument {type} passes to its base cannot be matched");
                }

                var constant = model.GetConstantValue(argument.Expression);
                if (constant.HasValue)
                {
                    passed[parameter.Name] = constant.Value;
                }
                else if (model.GetSymbolInfo(argument.Expression).Symbol is IParameterSymbol forwarded
                    && SymbolEqualityComparer.Default.Equals(forwarded.ContainingSymbol, constructor)
                    && (values.ContainsKey(forwarded.Name) || forwarded.HasExplicitDefaultValue))
                {
                    passed[parameter.Name] = values.TryGetValue(forwarded.Name, out var value) ? value : forwarded.ExplicitDefaultValue;
                }
                else
                {
                    throw new UnreadableAttributeException($"{type} computes '{argument.Expression}' for its base");
                }
            }

            return (baseConstructor, passed);
        }
    }
}
