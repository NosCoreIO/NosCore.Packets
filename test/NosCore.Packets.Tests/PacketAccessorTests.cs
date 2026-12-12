//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.Reading;

namespace NosCore.Packets.Tests
{
    // The generated accessors must describe each packet exactly as reflection would, or reading and
    // validation would quietly change for the packets where they differ.
    [TestClass]
    public class PacketAccessorTests
    {
        private static readonly HashSet<string> BaseNames =
            typeof(PacketBase).GetProperties().Select(p => p.Name).ToHashSet();

        [TestMethod]
        public void EveryPacketHasAGeneratedAccessor()
        {
            var missing = PacketCorpus.SerializableTypes
                .Where(t => !PacketAccessors.TryGet(t, out var accessor) || accessor.Create == null || accessor.Checks == null)
                .Select(t => t.FullName)
                .ToList();

            Assert.AreEqual(0, missing.Count, string.Join(Environment.NewLine, missing));
        }

        [TestMethod]
        public void GeneratedAccessorsMatchReflection()
        {
            var mismatches = new List<string>();
            foreach (var type in PacketCorpus.SerializableTypes)
            {
                if (!PacketAccessors.TryGet(type, out var accessor))
                {
                    continue;
                }

                var properties = type.GetProperties();
                var readable = properties.Where(p => !BaseNames.Contains(p.Name) && p.GetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0)
                    .Select(p => p.Name).Distinct().OrderBy(n => n, StringComparer.Ordinal);
                Compare(type, "getters", readable, accessor.Getters.Keys, mismatches);

                var writable = properties.Where(p => !BaseNames.Contains(p.Name) && p.SetMethod?.IsPublic == true && !IsInitOnly(p) && p.GetIndexParameters().Length == 0)
                    .Select(p => p.Name).Distinct().OrderBy(n => n, StringComparer.Ordinal);
                Compare(type, "setters", writable, accessor.Setters.Keys, mismatches);

                Compare(type, "checks", ReflectedChecks(type), (accessor.Checks ?? [])
                    .Select(c => $"{c.Name}:{c.Type.FullName}:{c.IsEnum}:{c.Required}"), mismatches);

                if (HasValidationAttributes(type) != accessor.HasValidationAttributes)
                {
                    mismatches.Add($"{type.FullName} validation attributes: reflection {HasValidationAttributes(type)}");
                }
            }

            Assert.AreEqual(0, mismatches.Count, string.Join(Environment.NewLine, mismatches));
        }

        [TestMethod]
        public void GeneratedAccessorsReadAndWriteTheProperties()
        {
            foreach (var type in PacketCorpus.PacketTypes)
            {
                var packet = PacketCorpus.Build(type, seed: 7);
                Assert.IsTrue(PacketAccessors.TryGet(type, out var accessor));
                foreach (var (name, set) in accessor.Setters)
                {
                    // One property at a time: some are views that rewrite another field.
                    var copy = accessor.Create?.Invoke();
                    Assert.IsNotNull(copy, type.FullName);
                    var value = accessor.Getters[name](packet);
                    set(copy, value);
                    var read = accessor.Getters[name](copy);
                    if (value is System.Collections.ICollection expected && read is System.Collections.ICollection actual)
                    {
                        CollectionAssert.AreEqual(expected, actual, $"{type.FullName}.{name}");
                    }
                    else
                    {
                        Assert.AreEqual(value, read, $"{type.FullName}.{name}");
                    }
                }
            }
        }

        private static void Compare(Type type, string what, IEnumerable<string> expected, IEnumerable<string> actual, List<string> mismatches)
        {
            var left = expected.OrderBy(n => n, StringComparer.Ordinal).ToList();
            var right = actual.OrderBy(n => n, StringComparer.Ordinal).ToList();
            if (!left.SequenceEqual(right))
            {
                mismatches.Add($"{type.FullName} {what}: reflection [{string.Join(", ", left)}] generated [{string.Join(", ", right)}]");
            }
        }

        private static IEnumerable<string> ReflectedChecks(Type type)
        {
            var nullability = new NullabilityInfoContext();
            return type.GetProperties()
                .Where(p => p.CanWrite && !BaseNames.Contains(p.Name))
                .Select(p => (p.Name, p.PropertyType, IsEnum: p.PropertyType.IsEnum,
                    Required: nullability.Create(p).WriteState is not NullabilityState.Nullable
                        && (!p.PropertyType.IsValueType || Nullable.GetUnderlyingType(p.PropertyType) != null)))
                .Where(p => p.IsEnum || p.Required)
                .Select(p => $"{p.Name}:{p.PropertyType.FullName}:{p.IsEnum}:{p.Required}");
        }

        private static bool HasValidationAttributes(Type type) =>
            typeof(IValidatableObject).IsAssignableFrom(type)
            || type.IsDefined(typeof(ValidationAttribute), true)
            || type.GetProperties().Any(p => p.IsDefined(typeof(ValidationAttribute), true));

        private static bool IsInitOnly(PropertyInfo property) =>
            property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers()
                .Contains(typeof(System.Runtime.CompilerServices.IsExternalInit)) == true;
    }
}
