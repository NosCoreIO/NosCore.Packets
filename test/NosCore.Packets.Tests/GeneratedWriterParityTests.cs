//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Attributes;
using NosCore.Packets.Interfaces;

namespace NosCore.Packets.Tests
{
    // Every packet type, filled many times over with awkward values (absent fields, empty lists, separators and
    // spaces inside strings, negative and undefined numbers, injected packets), must come out of the generated
    // writers exactly as the expression-tree serializer wrote it.
    [TestClass]
    public class GeneratedWriterParityTests
    {
        private const int Seeds = 60;

        private static readonly List<Type> Types = typeof(IPacket).Assembly.GetTypes()
            .Concat(typeof(GeneratedWriterParityTests).Assembly.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false } && typeof(PacketBase).IsAssignableFrom(t))
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .ToList();

        private static readonly List<Type> Headered = Types
            .Where(t => !string.IsNullOrEmpty(t.GetCustomAttribute<PacketHeaderAttribute>()?.Identification))
            // Its getter throws on the very first read in the process, whichever serializer makes it.
            .Where(t => t != typeof(ProbeServerPackets.SecondShapePacket))
            .ToList();

        private static readonly ExpressionTreeSerializer Reference = new(Types);

        private static readonly Serializer Generated = new(Types);

        [TestMethod]
        public void GeneratedWritersMatchTheExpressionTreeForEveryPacket()
        {
            var mismatches = new List<string>();
            var compared = 0;
            foreach (var type in Headered)
            {
                for (var seed = 0; seed < Seeds; seed++)
                {
                    var packet = (IPacket)new Filler(type.FullName!.GetHashCode(StringComparison.Ordinal) ^ seed).Fill(type, 0)!;
                    var expected = Write(Reference, packet);
                    var actual = Write(Generated, packet);
                    compared++;
                    if (expected != actual)
                    {
                        mismatches.Add($"{type.FullName} seed {seed}{Environment.NewLine}  tree:      {expected}{Environment.NewLine}  generated: {actual}");
                    }
                }
            }

            Assert.AreEqual(0, mismatches.Count,
                $"{mismatches.Count} of {compared} lines differ:{Environment.NewLine}{string.Join(Environment.NewLine, mismatches.Take(30))}");
        }

        private static string Write(ISerializer serializer, IPacket packet)
        {
            try
            {
                return serializer.Serialize(packet);
            }
            catch (Exception ex)
            {
                return $"<<threw {ex.GetType().Name}>>";
            }
        }

        private sealed class Filler(int seed)
        {
            private readonly Random _random = new(seed);

            private static readonly string[] Strings = { "", "a", "two words", "x^y", "a.b", "a|b", "-", "-1", "end ", " lead", "c/d", "e:f" };

            public object? Fill(Type type, int depth)
            {
                var instance = Construct(type);
                foreach (var property in type.GetProperties().Where(p => p.CanWrite && p.GetCustomAttributes(true).OfType<PacketIndexAttribute>().Any()))
                {
                    try
                    {
                        property.SetValue(instance, Value(property.PropertyType, depth));
                    }
                    catch (TargetInvocationException)
                    {
                    }
                    catch (ArgumentException)
                    {
                    }
                }

                return instance;
            }

            private static object Construct(Type type)
            {
                var ctor = type.GetConstructors().OrderBy(c => c.GetParameters().Length).First();
                return ctor.Invoke(ctor.GetParameters()
                    .Select(p => p.ParameterType.IsValueType && Nullable.GetUnderlyingType(p.ParameterType) == null
                        ? Activator.CreateInstance(p.ParameterType)
                        : null)
                    .ToArray());
            }

            private object? Value(Type type, int depth)
            {
                var underlying = Nullable.GetUnderlyingType(type);
                var canBeNull = underlying != null || !type.IsValueType;
                if (canBeNull && _random.Next(5) == 0)
                {
                    return null;
                }

                var actual = underlying ?? type;
                if (actual == typeof(string))
                {
                    return Strings[_random.Next(Strings.Length)];
                }

                if (actual == typeof(bool))
                {
                    return _random.Next(2) == 0;
                }

                if (actual.IsEnum)
                {
                    var values = Enum.GetValues(actual);
                    var raw = values.Length > 0 && _random.Next(6) != 0
                        ? values.GetValue(_random.Next(values.Length))!
                        : Convert.ChangeType(_random.Next(0, 100), Enum.GetUnderlyingType(actual), CultureInfo.InvariantCulture);
                    return Enum.ToObject(actual, raw);
                }

                if (actual == typeof(char))
                {
                    return (char)('a' + _random.Next(26));
                }

                if (actual.IsPrimitive || actual == typeof(decimal))
                {
                    var raw = _random.Next(8) switch
                    {
                        0 => -1.0,
                        1 => 0.0,
                        2 => 1.5,
                        _ => _random.Next(0, 120),
                    };
                    var unsigned = actual == typeof(byte) || actual == typeof(ushort) || actual == typeof(uint) || actual == typeof(ulong);
                    if (unsigned && raw < 0 || actual != typeof(float) && actual != typeof(double) && actual != typeof(decimal) && raw % 1 != 0)
                    {
                        raw = 7;
                    }

                    return Convert.ChangeType(raw, actual, CultureInfo.InvariantCulture);
                }

                if (actual == typeof(Guid))
                {
                    return new Guid(_random.Next(), 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }

                if (actual == typeof(DateTime))
                {
                    return new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(_random.Next(100000));
                }

                if (depth > 2)
                {
                    return null;
                }

                if (actual == typeof(IPacket))
                {
                    return Fill(Headered[_random.Next(Headered.Count)], depth + 1);
                }

                if (typeof(IPacket).IsAssignableFrom(actual))
                {
                    return actual.IsAbstract ? null : Fill(actual, depth + 1);
                }

                if (typeof(ICollection).IsAssignableFrom(actual))
                {
                    return List(actual, depth);
                }

                return null;
            }

            private object? List(Type listType, int depth)
            {
                var element = listType.IsArray ? listType.GetElementType()! : listType.GenericTypeArguments.FirstOrDefault();
                if (element == null)
                {
                    var untyped = listType.GetConstructors().FirstOrDefault(c => c.GetParameters().Length == 1)?.Invoke(new object[] { 4 }) as IList;
                    for (var i = _random.Next(5); i > 0 && untyped != null; i--)
                    {
                        untyped.Add(_random.Next(2) == 0 ? _random.Next(-1, 50) : Strings[_random.Next(Strings.Length)]);
                    }

                    return untyped;
                }

                var items = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(element))!;
                var count = _random.Next(4);
                for (var i = 0; i < count; i++)
                {
                    var item = Value(element, depth + 1);
                    if (item != null || !element.IsValueType || Nullable.GetUnderlyingType(element) != null)
                    {
                        items.Add(item);
                    }
                }

                if (listType.IsArray)
                {
                    var array = Array.CreateInstance(element, items.Count);
                    items.CopyTo(array, 0);
                    return array;
                }

                return listType.IsInstanceOfType(items) ? items : null;
            }
        }
    }
}
