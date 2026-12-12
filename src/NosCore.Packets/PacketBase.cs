//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using NosCore.Packets.Interfaces;
using NosCore.Packets.Reading;

namespace NosCore.Packets
{
    public abstract class PacketBase : IPacket
    {
        public string? Header { get; set; }

        public ushort? KeepAliveId { get; set; }

        // A packet held in another packet's field is written with a leading '#' ("dlgi #rstart^1 rstart 92 0 0" has
        // one of each); the client sends it back exactly as written.
        public bool IsWrittenWithoutHash { get; set; }

        private readonly List<ValidationResult> _validationResult = new ();
        public List<ValidationResult> ValidationResult
        {
            get
            {
                if (_validationResult.Count == 0)
                {
                    var _ = IsValid;
                }

                return _validationResult;
            }
        }

        private static readonly RequiredAttribute RequiredField = new() { AllowEmptyStrings = true };

        private static readonly ConcurrentDictionary<Type, Shape> Shapes = new();

        internal readonly record struct Field(string Name, Type Type, Func<object, object?> Read, bool IsEnum, bool Required);

        // Only the fields that can fail a check: an enum, or a reference that must not be null.
        internal sealed record Shape(Field[] Fields, bool HasAttributes);

        private static Shape ShapeOf(Type type) => Shapes.GetOrAdd(type, static t =>
            PacketAccessors.TryGet(t, out var accessor) && accessor.Checks is { } checks
                ? new Shape(checks.Select(check => new Field(check.Name, check.Type, check.Read, check.IsEnum, check.Required)).ToArray(),
                    accessor.HasValidationAttributes)
                : ReflectedShape(t));

        // The shape of a packet declared where the generator did not run.
        internal static Shape ReflectedShape(Type t)
        {
            var baseNames = typeof(PacketBase).GetProperties().Select(o => o.Name).ToHashSet();
            var nullability = new NullabilityInfoContext();
            // A property that cannot be set is a view of other fields, not a field of the line.
            var fields = t.GetProperties()
                .Where(x => x.CanWrite && !baseNames.Contains(x.Name))
                .Select(x => new Field(x.Name, x.PropertyType, Getter(t, x), x.PropertyType.IsEnum,
                    nullability.Create(x).WriteState is not NullabilityState.Nullable
                    && (!x.PropertyType.IsValueType || Nullable.GetUnderlyingType(x.PropertyType) != null)))
                .Where(x => x.IsEnum || x.Required)
                .ToArray();
            var hasAttributes = typeof(IValidatableObject).IsAssignableFrom(t)
                || t.IsDefined(typeof(ValidationAttribute), true)
                || t.GetProperties().Any(x => x.IsDefined(typeof(ValidationAttribute), true));
            return new Shape(fields, hasAttributes);
        }

        private static Func<object, object?> Getter(Type type, PropertyInfo property)
        {
            var instance = Expression.Parameter(typeof(object));
            var read = Expression.Property(Expression.Convert(instance, type), property);
            return Expression.Lambda<Func<object, object?>>(Expression.Convert(read, typeof(object)), instance).Compile();
        }

        public bool IsValid
        {
            get
            {
                _validationResult.Clear();
                var shape = ShapeOf(GetType());
                ValidationContext? context = null;
                foreach (var member in shape.Fields)
                {
                    var value = member.Read(this);
                    if (member.IsEnum && value != null && !Enum.IsDefined(member.Type, value))
                    {
                        _validationResult.Add(new ValidationResult("Invalid Enum value", new[] { member.Name }));
                    }

                    if (member.Required && value == null)
                    {
                        context ??= new ValidationContext(this);
                        if (RequiredField.GetValidationResult(value, context) is { } result)
                        {
                            _validationResult.Add(result);
                        }
                    }
                }

                if (shape.HasAttributes)
                {
                    Validator.TryValidateObject(this, context ?? new ValidationContext(this), _validationResult, true);
                }

                return _validationResult.Count == 0;
            }
        }
    }
}