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
using System.Reflection;
using NosCore.Packets.Interfaces;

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

        private static readonly ConcurrentDictionary<Type, Field[]> Fields = new();

        private readonly record struct Field(PropertyInfo Property, bool IsEnum, bool Required);

        // A property that cannot be set is a view of other fields, not a field of the line.
        private static Field[] FieldsOf(Type type) => Fields.GetOrAdd(type, static t =>
        {
            var baseNames = typeof(PacketBase).GetProperties().Select(o => o.Name).ToHashSet();
            var nullability = new NullabilityInfoContext();
            return t.GetProperties()
                .Where(x => x.CanWrite && !baseNames.Contains(x.Name))
                .Select(x => new Field(x, x.PropertyType.IsEnum,
                    nullability.Create(x).WriteState is not NullabilityState.Nullable))
                .ToArray();
        });

        public bool IsValid
        {
            get
            {
                _validationResult.Clear();
                var vc = new ValidationContext(this);
                foreach (var member in FieldsOf(GetType()))
                {
                    var value = member.Property.GetValue(this);
                    if (member.IsEnum && value != null && !Enum.IsDefined(member.Property.PropertyType, value))
                    {
                        _validationResult.Add(new ValidationResult("Invalid Enum value",
                            new[] { member.Property.Name }));
                    }

                    if (member.Required && value == null)
                    {
                        var result = RequiredField.GetValidationResult(value, vc);
                        if (result != null)
                        {
                            _validationResult.Add(result);
                        }
                    }
                }

                Validator.TryValidateObject(this, vc, _validationResult, true);
                return !_validationResult.Any();
            }
        }
    }
}