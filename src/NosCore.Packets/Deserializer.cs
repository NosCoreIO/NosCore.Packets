//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using NosCore.Packets.Attributes;
using NosCore.Packets.Interfaces;
using NosCore.Packets.Reading;

namespace NosCore.Packets
{
    public class TypeCreator
    {
        internal TypeCreator(Type packetType, PacketLayout layout, Func<object> create, Lazy<object?> firstFieldDefault)
        {
            PacketType = packetType;
            Layout = layout;
            Create = create;
            FirstFieldDefault = firstFieldDefault;
            KeepsVerticalTabs = layout.HoldsVerticalTabs();
        }

        public int PropertyAmount { get; set; }
        public Type PacketType { get; }
        public Delegate? Constructor { get; set; }

        public Dictionary<Tuple<Type, PacketIndexAttribute, string, IEnumerable<ValidationAttribute>>, Delegate> PacketDeserializerDictionary = new Dictionary<Tuple<Type, PacketIndexAttribute, string, IEnumerable<ValidationAttribute>>, Delegate>();

        internal PacketLayout Layout { get; }

        internal Func<object> Create { get; }

        // One per field of the layout, in the same order.
        internal Action<object, object?>[] Setters { get; init; } = Array.Empty<Action<object, object?>>();

        // The first field, and the value a fresh packet holds in it: what this shape claims when it shares its header.
        // The value is read on the first shared-header line rather than at registration, so a getter that cannot
        // run on a fresh packet only fails the lines that need it.
        internal PacketField? FirstField { get; init; }

        internal Lazy<object?> FirstFieldDefault { get; }

        internal bool KeepsVerticalTabs { get; }
    }

    public static class TypeExtension
    {
        private static readonly ConcurrentDictionary<Type, Func<object?>> Defaults = new();

        // Each call gets a box of its own, so a caller mutating a struct default cannot change the next caller's.
        public static object? GetDefaultValue(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            return Defaults.GetOrAdd(type, static type => type.IsValueType && Nullable.GetUnderlyingType(type) == null
                ? () => Activator.CreateInstance(type)
                : static () => null)();
        }

        //https://stackoverflow.com/questions/35913495/moving-from-reflection-to-expression-tree
        public static Func<IEnumerable<object?>, object> GetAndFillListMethod(this Type genericType)
        {
            var listType = typeof(List<>);
            var listGenericType = listType.MakeGenericType(genericType);

            var values = Expression.Parameter(typeof(IEnumerable<object?>), "values");

            var ctor = listGenericType.GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .OrderBy(x=>x.GetParameters().Length).First();

            var instance = Expression.Variable(listGenericType, "list");

            var parameters = ctor.GetParameters();
            var parameterExpression = parameters.Select(p => Expression.Default(p.ParameterType)).ToArray();
            var assign = Expression.Assign(instance, Expression.New(ctor, parameterExpression));

            var addMethod = listGenericType.GetMethod("AddRange", new[] { typeof(IEnumerable<>).MakeGenericType(genericType) })
                ?? throw new MissingMethodException(listGenericType.Name, "AddRange");

            var castMethod = (typeof(Enumerable).GetMethod("Cast", new[] { typeof(IEnumerable) })
                ?? throw new MissingMethodException(nameof(Enumerable), nameof(Enumerable.Cast))).MakeGenericMethod(genericType);

            var castCall = Expression.Call(castMethod, values);
            var addCall = Expression.Call(instance, addMethod, castCall);

            var block = Expression.Block(
                new[] { instance },
                assign,
                addCall,
                Expression.Convert(instance, typeof(object))
            );

            return (Func<IEnumerable<object?>, object>)Expression.Lambda(block, values).Compile();
        }
    }

    public class Deserializer : IDeserializer
    {
        private readonly Dictionary<string, TypeCreator> _packetDeserializerDictionary = new Dictionary<string, TypeCreator>();
        private readonly Dictionary<string, List<TypeCreator>> _sharedHeaders = new Dictionary<string, List<TypeCreator>>();
        private readonly ConcurrentDictionary<List<TypeCreator>, Serializer> _sharedWriters = new();
        private volatile Dictionary<Type, TypeCreator>? _creatorsByType;
        private readonly Dictionary<string, TypeCreator> _nestedDeserializerDictionary = new Dictionary<string, TypeCreator>();

        // The headers of several words under their first word, the longest first, with what each one stands for.
        private readonly Dictionary<string, List<(string Phrase, string Replacement)>> _phrases = new(StringComparer.OrdinalIgnoreCase);

        // The nested types read the packets another packet carries, such as the answer of a dialog, where their
        // header is also held by one of the types read as whole lines.
        public Deserializer(IEnumerable<Type> types, IEnumerable<Type> nestedTypes) : this(types)
        {
            foreach (var type in nestedTypes)
            {
                var creator = CreateTypeCreator(type);
                var header = type.GetCustomAttribute<PacketHeaderAttribute>()?.Identification ?? type.Name;
                _nestedDeserializerDictionary[header] = creator;
                foreach (var alias in type.GetCustomAttributes<PacketHeaderAliasAttribute>())
                {
                    _nestedDeserializerDictionary[alias.Identification] = creator;
                }
            }
        }

        public Deserializer(IEnumerable<Type> types)
        {
            foreach (var type in types)
            {
                Register(type);
            }
        }

        private void Register(Type type)
        {
            _creatorsByType = null;
            var headerAttribute = type.GetCustomAttribute<PacketHeaderAttribute>();
            var header = headerAttribute?.Identification;
            if (_packetDeserializerDictionary.ContainsKey(header ?? type.Name))
            {
                if (type.Namespace?.Contains("ServerPackets") == true)
                {
                    if (headerAttribute is { AllowDuplicateHeader: true, Identification: var sharedHeader }
                        && _packetDeserializerDictionary[sharedHeader].PacketType.Namespace?.Contains("ServerPackets") == true)
                    {
                        if (!_sharedHeaders.TryGetValue(sharedHeader, out var shared))
                        {
                            shared = new List<TypeCreator> { _packetDeserializerDictionary[sharedHeader] };
                            _sharedHeaders.Add(sharedHeader, shared);
                        }

                        shared.Add(CreateTypeCreator(type));
                    }

                    return;
                }

                _packetDeserializerDictionary.Remove(header ?? type.Name);
                _sharedHeaders.Remove(header ?? type.Name);
            }

            var creator = CreateTypeCreator(type);
            _packetDeserializerDictionary.Add(header ?? type.Name, creator);
            var aliases = type.GetCustomAttributes<PacketHeaderAliasAttribute>().ToList();
            foreach (var phrase in aliases.Where(alias => alias.Identification.Contains(' ')))
            {
                RegisterPhrase(phrase, header ?? type.Name);
            }

            foreach (var alias in aliases.Select(s => s.Identification).Where(alias => !alias.Contains(' ')))
            {
                if (_packetDeserializerDictionary.ContainsKey(alias) &&
                    _packetDeserializerDictionary[alias].PacketType == creator.PacketType)
                {
                    continue;
                }
                _packetDeserializerDictionary.Add(alias, creator);
            }
        }

        private void RegisterPhrase(PacketHeaderAliasAttribute alias, string header)
        {
            var firstWord = alias.Identification[..alias.Identification.IndexOf(' ')];
            if (!_phrases.TryGetValue(firstWord, out var phrases))
            {
                _phrases.Add(firstWord, phrases = new List<(string Phrase, string Replacement)>());
            }

            phrases.Add((alias.Identification, alias.FirstField == null ? header : $"{header} {alias.FirstField}"));
            phrases.Sort((left, right) => right.Phrase.Length.CompareTo(left.Phrase.Length));
        }

        private string? WithOneWordHeader(string line, string firstWord, int start)
        {
            if (!_phrases.TryGetValue(firstWord, out var phrases))
            {
                return null;
            }

            foreach (var (phrase, replacement) in phrases)
            {
                var end = start + phrase.Length;
                if (string.Compare(line, start, phrase, 0, phrase.Length, StringComparison.OrdinalIgnoreCase) == 0
                    && (end == line.Length || line[end] == ' '))
                {
                    return string.Concat(line.AsSpan(0, start), replacement, line.AsSpan(end));
                }
            }

            return null;
        }

        private static TypeCreator CreateTypeCreator(Type type)
        {
            var layout = PacketLayout.Of(type);
            PacketAccessors.TryGet(type, out var accessor);
            var create = accessor?.Create ?? Constructor(type);

            var setters = new Action<object, object?>[layout.Fields.Length];
            var dictionary = new Dictionary<Tuple<Type, PacketIndexAttribute, string, IEnumerable<ValidationAttribute>>, Delegate>();
            for (var position = 0; position < layout.Fields.Length; position++)
            {
                var field = layout.Fields[position];
                setters[position] = accessor != null && accessor.Setters.TryGetValue(field.Name, out var generated)
                    ? generated
                    : Setter(type, field.Property);
                dictionary.Add(Tuple.Create(field.Type, field.Index, field.Name, field.Property.GetCustomAttributes(true).OfType<ValidationAttribute>()), setters[position]);
            }

            var first = layout.Fields.FirstOrDefault(field => field.Index.Index == 0);
            // A getter that failed is tried again on the next line rather than failing every line after it.
            var firstFieldDefault = new Lazy<object?>(() => first == null ? null
                : accessor != null && accessor.Getters.TryGetValue(first.Name, out var read) ? read(create()) : first.Property.GetValue(create()),
                LazyThreadSafetyMode.PublicationOnly);
            return new TypeCreator(type, layout, create, firstFieldDefault)
            {
                PropertyAmount = layout.MaxIndex,
                Constructor = create,
                PacketDeserializerDictionary = dictionary,
                Setters = setters,
                FirstField = first,
            };
        }

        private static Func<object> Constructor(Type type)
        {
            var ctor = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .OrderBy(x => x.GetParameters().Length).First();
            return Expression.Lambda<Func<object>>(Expression.New(ctor,
                ctor.GetParameters().Select(p => Expression.Default(p.ParameterType)))).Compile();
        }

        private static Action<object, object?> Setter(Type packetType, PropertyInfo property)
        {
            var packet = Expression.Parameter(typeof(object));
            var value = Expression.Parameter(typeof(object));

            // A field computed from the others is read past and not stored.
            if (!property.CanWrite)
            {
                return static (_, _) => { };
            }

            var type = property.PropertyType;
            // A missing value leaves a value-type field at its default.
            var typed = type.IsValueType
                ? Expression.Condition(Expression.Equal(value, Expression.Constant(null)), Expression.Default(type), Expression.Convert(value, type))
                : (Expression)Expression.Convert(value, type);
            return Expression.Lambda<Action<object, object?>>(
                Expression.Assign(Expression.Property(Expression.Convert(packet, packetType), property), typed),
                packet, value).Compile();
        }

        private TypeCreator? CreatorOf(Type type)
        {
            var creators = _creatorsByType;
            if (creators == null)
            {
                creators = new Dictionary<Type, TypeCreator>();
                foreach (var creator in _packetDeserializerDictionary.Values)
                {
                    creators.TryAdd(creator.PacketType, creator);
                }

                _creatorsByType = creators;
            }

            return creators.TryGetValue(type, out var found) ? found : null;
        }

        public IPacket Deserialize(string packetContent) => Read(packetContent, nested: false) switch
        {
            IPacket packet => packet,
            var failure => throw ((Unreadable)failure).ToException(packetContent),
        };

        // Reads a line as an IPacket, or returns an Unreadable when it cannot: shapes that do not fit are tried
        // without throwing, and only the public Deserialize turns the failure into an exception.
        private object Read(string packetContent, bool nested)
        {
            if (!Nesting.TryEnter())
            {
                return new Unreadable(new ArgumentException($"A packet nests more than {Nesting.Max} packets.")
                {
                    Data =
                    {
                        ["Packet"] = packetContent
                    }
                });
            }

            try
            {
                var isSpecial = false;
                // The header is read with '^' as a space and without the blanks closing the line.
                var packetstring = packetContent.Replace('^', ' ').TrimEnd();
                var position = 0;
                var first = NextField(packetstring, ref position) ?? throw new InvalidOperationException("A line holds no header.");
                var includesKeepAliveIdentity = ushort.TryParse(first, NumberStyles.Integer, CultureInfo.InvariantCulture, out var keepalive);
                var header = includesKeepAliveIdentity ? NextField(packetstring, ref position) ?? throw new InvalidOperationException("A line holds a keep-alive number and no header.") : first;
                if (WithOneWordHeader(packetContent, header, includesKeepAliveIdentity ? first.Length + 1 : 0) is { } line)
                {
                    return Read(line, nested);
                }

                // A packet another one carried without its '#' comes back with '^' after its header ("guri^9999").
                var isCaretJoined = position > 0 && packetContent[position - 1] == '^';
                var firstToken = NextField(packetstring, ref position);
                // The body of an unknown line starts after its header as written, '#' included.
                var headerLength = header.Length;
                if (header.Length >= 1 && header[0] is '/' or ':' or ';' or '#')
                {
                    if (header[0] == '#')
                    {
                        isSpecial = true;
                        header = header.Replace("#", "");
                    }
                    else
                    {
                        header = header[0].ToString();
                        headerLength = 1;
                        // What follows a chat prefix is text, in which a '^' joins nothing.
                        isCaretJoined = false;
                        packetContent = packetContent.Insert(packetContent.IndexOf(header[0]) + 1, " ");
                    }
                }

                if (nested && _nestedDeserializerDictionary.TryGetValue(header, out var nestedCreator))
                {
                    var read = DeserializeIPacket(nestedCreator, isSpecial || isCaretJoined ? packetstring : packetContent, includesKeepAliveIdentity, true);
                    if (read is IPacket packet)
                    {
                        packet.Header = header;
                        packet.KeepAliveId = includesKeepAliveIdentity ? keepalive : null;
                    }

                    return read;
                }

                if (_packetDeserializerDictionary.TryGetValue(header, out var creator))
                {
                    var content = isSpecial || isCaretJoined ? packetstring : packetContent;
                    var read = _sharedHeaders.TryGetValue(header, out var shared)
                        ? DeserializeShared(shared, firstToken, content, includesKeepAliveIdentity)
                        : DeserializeIPacket(creator, content, includesKeepAliveIdentity, true);
                    if (read is IPacket packet)
                    {
                        packet.Header = header;
                        packet.KeepAliveId = includesKeepAliveIdentity ? keepalive : null;
                    }

                    return read;
                }

                var bodyIndex = (includesKeepAliveIdentity ? first.Length + 2 : 1) + headerLength;
                return new UnresolvedPacket
                {
                    Header = header,
                    KeepAliveId = includesKeepAliveIdentity ? keepalive : null,
                    Body = bodyIndex >= packetContent.Length ? "" : packetContent.Substring(bodyIndex)
                };
            }
            catch (Exception ex)
            {
                return new Unreadable(ex);
            }
            finally
            {
                Nesting.Exit();
            }
        }

        // Why a line, or a field of it, could not be read as a shape.
        private sealed class Unreadable
        {
            private readonly Exception? _exception;
            private readonly string? _reason;

            public Unreadable(Exception exception) => _exception = exception;

            // The token is left out: the line is in Data["Packet"], and a message may be logged where it should not.
            public Unreadable(PacketField field) =>
                _reason = $"{field.Property.DeclaringType?.Name}.{field.Name} cannot be read.";

            public ArgumentException ToException(string packetContent) =>
                new(null, _exception ?? new FormatException(_reason))
                {
                    Data =
                    {
                        ["Packet"] = packetContent
                    }
                };
        }

        // The protocol carries a packet inside another one at most a couple of levels deep, while a packet that
        // holds the rest of its line as a packet can be chained by a line repeating it, one call per link.
        private static class Nesting
        {
            public const int Max = 8;

            [ThreadStatic]
            private static int _depth;

            public static bool TryEnter()
            {
                if (_depth >= Max)
                {
                    return false;
                }

                _depth++;
                return true;
            }

            public static void Exit() => _depth--;
        }

        // The next of the line's space-separated fields, or null past the last one.
        private static string? NextField(string line, ref int position)
        {
            if (position < 0)
            {
                return null;
            }

            var end = line.IndexOf(' ', position);
            var field = end < 0 ? line[position..] : line[position..end];
            position = end < 0 ? -1 : end + 1;
            return field;
        }

        // A packet's tokens are the runs of non-blank characters, with an empty token for every further blank
        // between two of them or closing the line ("a  b " is "a", "", "b", ""); a blank opening the line is not one.
        // A carriage return is not a blank: it separates two texts that each keep their spaces (rbr's title and
        // description). A vertical tab separates the fields of a login line, but stands for a space in a text the
        // client writes it into (a note's title and message), so it is no blank in a packet holding such a text.
        private static string[] Tokenize(string content, bool keepsVerticalTabs = false)
        {
            var blanks = (content.Contains('\r'), keepsVerticalTabs) switch
            {
                (true, true) => BlanksButCarriageReturnAndVerticalTab,
                (true, false) => BlanksButCarriageReturn,
                (false, true) => BlanksButVerticalTab,
                _ => null
            };
            var tokens = content.Split(blanks);
            return tokens[0].Length == 0 ? tokens[1..] : tokens;
        }

        private static char[] BlanksBut(params char[] kept) => Enumerable.Range(0, char.MaxValue + 1)
            .Select(code => (char)code)
            .Where(character => char.IsWhiteSpace(character) && !kept.Contains(character))
            .ToArray();

        private static readonly char[] BlanksButCarriageReturn = BlanksBut('\r');

        private static readonly char[] BlanksButVerticalTab = BlanksBut('\v');

        private static readonly char[] BlanksButCarriageReturnAndVerticalTab = BlanksBut('\r', '\v');

        // The tokens a packet read from the given parts would have, had they been joined with spaces and tokenized.
        private static string[] Tokenize(string[] parts) => parts.Length > 0 && parts[0].Length == 0 ? parts[1..] : parts;

        // Packets sharing a header are told apart by their first field, which each one sets to its own value.
        // Where several share that value too, the one whose reading writes the line back unchanged is the one sent.
        private object DeserializeShared(List<TypeCreator> shared, string? firstToken, string packetContent, bool includesKeepAliveIdentity)
        {
            var candidates = shared.Where(creator => StartsWith(creator, firstToken)).ToList();
            if (candidates.Count == 0)
            {
                // The shapes that leave their first field at the default read the lines no other shape claims.
                candidates.AddRange(shared.Where(creator => !ClaimsFirstField(creator)));
            }

            if (candidates.Count == 0)
            {
                candidates.Add(shared[0]);
            }

            if (candidates.Count == 1)
            {
                return DeserializeIPacket(candidates[0], packetContent, includesKeepAliveIdentity, true);
            }

            IPacket? readable = null;
            IPacket? writtenBack = null;
            Unreadable? failure = null;
            foreach (var creator in candidates)
            {
                object read;
                try
                {
                    read = DeserializeIPacket(creator, packetContent, includesKeepAliveIdentity, true);
                }
                catch (Exception ex)
                {
                    read = new Unreadable(ex);
                }

                if (read is not IPacket packet)
                {
                    failure ??= (Unreadable)read;
                    continue;
                }

                readable ??= packet;
                // Two shapes can write a line back alike; the one whose values its enumerations name is the one sent.
                if (WritesBack(shared, packet, packetContent))
                {
                    if (packet.IsValid)
                    {
                        return packet;
                    }

                    writtenBack ??= packet;
                }
            }

            return writtenBack ?? readable ?? (object?)failure ?? new Unreadable(new InvalidOperationException());
        }

        private static bool StartsWith(TypeCreator creator, string? firstToken)
        {
            var first = creator.FirstField;
            if (first == null || firstToken == null || (!first.IsScalar && first.Type != typeof(string)))
            {
                return false;
            }

            var own = creator.FirstFieldDefault.Value;
            if (first.Type == typeof(string))
            {
                // A text first field claims only the token it holds, even an empty one ("score  5 ...").
                return own is string text && text == firstToken;
            }

            if ((first.Underlying ?? first.Type).IsEnum)
            {
                return Enum.TryParse(first.Underlying ?? first.Type, firstToken, out var parsed) && Equals(own, parsed);
            }

            return DeserializeDefault(first, firstToken) is var value and not Unreadable && Equals(own, value);
        }

        private static bool ClaimsFirstField(TypeCreator creator) =>
            creator.FirstField is { } first && !Equals(creator.FirstFieldDefault.Value, first.Type.IsValueType ? first.Default : null);

        private bool WritesBack(List<TypeCreator> shared, IPacket packet, string packetContent)
        {
            var writer = _sharedWriters.GetOrAdd(shared, s => new Serializer(s.Select(c => c.PacketType)));
            try
            {
                return string.Equals(writer.Serialize(packet), packetContent.TrimEnd(), StringComparison.Ordinal);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private object DeserializeIPacket(TypeCreator dic, string packetContent, bool includesKeepAliveIdentity, bool hasHeader) =>
            DeserializeIPacket(dic, Tokenize(packetContent, dic.KeepsVerticalTabs), (hasHeader ? 1 : 0) + (includesKeepAliveIdentity ? 1 : 0), hasHeader);

        private object DeserializeIPacket(TypeCreator dic, string[] tokens, int start, bool hasHeader)
        {
            if (!hasHeader)
            {
                var parts = tokens;
                var first = start;
                return DeserializeFields(dic, ref parts, ref first, hasHeader, inLine: false, lastInLine: true);
            }

            // The client sends one of its talk lines with a second blank after the header ("n_run  346 0 ..."). A number
            // or a named value is never blank, so the blank is not a field when the packet opens with one of those.
            if (dic.FirstField is { IsScalar: true, AcceptsNull: false })
            {
                while (start < tokens.Length - 1 && tokens[start].Length == 0)
                {
                    start++;
                }
            }

            var matches = tokens;
            var position = start;

            object read;
            try
            {
                read = DeserializeFields(dic, ref matches, ref position, hasHeader, inLine: false, lastInLine: true);
            }
            catch (Exception ex)
            {
                read = new Unreadable(ex);
            }

            if (read is IPacket)
            {
                return read;
            }

            // An optional field ahead of the last one can be left out of the line entirely; when reading it
            // shifts every later field off its type, the line is read again without it.
            foreach (var optional in dic.Layout.LeftOutCandidates)
            {
                try
                {
                    var retry = tokens;
                    var retryStart = start;
                    if (DeserializeFields(dic, ref retry, ref retryStart, hasHeader, inLine: false,
                            lastInLine: true, leftOut: optional) is IPacket packet)
                    {
                        return packet;
                    }
                }
                catch (Exception)
                {
                    // the next optional field is tried
                }
            }

            return read;
        }

        // Reads a packet's fields from the tokens at a position. A sub-packet written with spaces between its
        // fields is read inLine, from its parent's own tokens, so whatever its fields span is consumed.
        private object DeserializeFields(TypeCreator dic, ref string[] matches, ref int start, bool hasHeader, bool inLine, bool lastInLine, string? leftOut = null)
        {
            var deg = (IPacket)dic.Create();
            var fields = dic.Layout.Fields;
            if (matches.Length == 0 || fields.Length == 0)
            {
                return deg;
            }

            var trueIndex = -1;
            var absent = -1;
            for (var position = 0; position < fields.Length; position++)
            {
                var field = fields[position];
                var set = dic.Setters[position];
                if (field.Name == leftOut)
                {
                    if (field.AcceptsNull)
                    {
                        set(deg, null);
                    }

                    continue;
                }

                if (position == absent || field.PresentWhen?.Holds(deg) == false)
                {
                    continue;
                }

                var isMaxIndex = field.Index.Index == dic.Layout.MaxIndex && lastInLine;
                var currentIndex = inLine ? start + position : field.Index.Index + start;
                trueIndex = trueIndex == -1 ? (inLine ? start : currentIndex) : trueIndex;

                // An optional field is left out when the rest of the line only holds the required fields after it.
                if (field.Index.IsOptional && field.RequiredAfter > 0 && lastInLine && matches.Length - trueIndex <= field.RequiredAfter)
                {
                    if (field.AcceptsNull)
                    {
                        set(deg, null);
                    }

                    continue;
                }

                if (trueIndex < matches.Length)
                {
                    if (matches[trueIndex].Length == 0 && field.IsScalar)
                    {
                        trueIndex++;
                        continue;
                    }

                    // A field written with its own separator rides on the token before it ("familyId.title");
                    // when it is left out, the token has no separator and the field reads as absent.
                    if ((hasHeader || inLine) && position + 1 < fields.Length && fields[position + 1].JoinedSeparator is { } joinedSeparator)
                    {
                        var at = matches[trueIndex].IndexOf(joinedSeparator, StringComparison.Ordinal);
                        if (at < 0)
                        {
                            absent = position + 1;
                        }
                        else
                        {
                            matches = SplitToken(matches, trueIndex, at, joinedSeparator.Length);
                        }
                    }

                    var value = field.FreeTextWhen?.Holds(deg) == true
                        ? ReadFreeText(matches, ref trueIndex)
                        : DeserializeValue(field, ref matches, ref trueIndex, isMaxIndex, field.RequiredAfter);
                    if (value is Unreadable)
                    {
                        return value;
                    }

                    set(deg, value);
                }
                else if (isMaxIndex && field.Type == typeof(string))
                {
                    // Null even where the property is not nullable: that is what makes validation reject a line
                    // missing a required name.
                    set(deg, null);
                }
                else if (field.Index.IsOptional && field.Underlying != null)
                {
                    set(deg, null);
                }
                else
                {
                    break;
                }
            }

            if (inLine)
            {
                start = Math.Max(trueIndex, start);
            }

            return deg;
        }

        private static string[] SplitToken(string[] matches, int index, int at, int separatorLength)
        {
            var split = new string[matches.Length + 1];
            Array.Copy(matches, split, index);
            split[index] = matches[index][..at];
            split[index + 1] = matches[index][(at + separatorLength)..];
            Array.Copy(matches, index + 1, split, index + 2, matches.Length - index - 1);
            return split;
        }

        // The blanks the server leaves at the end of the line are not part of the text.
        private static Game18NArguments ReadFreeText(string[] matches, ref int currentIndex)
        {
            var text = string.Join(' ', matches, currentIndex, matches.Length - currentIndex).TrimEnd();
            currentIndex = matches.Length;
            return new Game18NArguments(1) { text };
        }

        private object? DeserializeValue(PacketField field, ref string[] matches, ref int currentIndex, bool isMaxIndex, int reserved)
        {
            switch (field.Kind)
            {
                case FieldKind.Text:
                    var text = DeserializeString(matches, ref currentIndex, isMaxIndex);
                    return field.Index.EscapeSpaces && text is string escaped
                        ? escaped.Replace(field.Index.SpaceEscape, " ", StringComparison.Ordinal)
                        : text;
                case FieldKind.Guid:
                    var guid = matches[currentIndex++];
                    return guid == "NONE" ? null : Guid.TryParse(guid, out var parsedGuid) ? parsedGuid : new Unreadable(field);
                case FieldKind.Boolean:
                    var boolean = matches[currentIndex++];
                    return boolean == "-1" ? null : boolean == "1";
                case FieldKind.Enumeration:
                    return DeserializeEnum(field, matches[currentIndex++]);
                case FieldKind.Arguments:
                    // Game18NArguments is a non-generic IList<object> holding the rest of the line: numeric tokens
                    // go in as long, the others as string.
                    var argumentCount = field.Index is PacketListIndexAttribute { Length: > 0 } fixedLength
                        ? Math.Min((int)fixedLength.Length, matches.Length - currentIndex)
                        : matches.Length - currentIndex;
                    var g18n = new Game18NArguments(Math.Max(1, argumentCount));
                    var argumentEnd = currentIndex + argumentCount;
                    while (currentIndex < argumentEnd)
                    {
                        var token = matches[currentIndex++];
                        g18n.Add(long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var longValue) ? longValue : token);
                    }
                    return g18n;
                case FieldKind.Array:
                    var read = DeserializeList(field, matches, ref currentIndex, isMaxIndex, reserved);
                    if (read is Unreadable)
                    {
                        return read;
                    }

                    var items = read as IList;
                    var array = Array.CreateInstance(field.RequiredElementType, items?.Count ?? 0);
                    items?.CopyTo(array, 0);
                    return array;
                case FieldKind.List:
                    if (field.ElementType == null)
                    {
                        throw new InvalidOperationException($"{field.Name} is a collection with no element type.");
                    }

                    return DeserializeList(field, matches, ref currentIndex, isMaxIndex, reserved);
                case FieldKind.AnyPacket when field.Index.RemoveHash && isMaxIndex:
                    var inlinePacket = string.Join(' ', matches, currentIndex, matches.Length - currentIndex);
                    currentIndex = matches.Length;
                    return Read(inlinePacket, nested: true);
                case FieldKind.AnyPacket when field.Index.RemoveHeader && field.Index.EmbeddedHeader != null:
                    var fields = matches[currentIndex++];
                    return fields == "-1" ? null : Read($"{field.Index.EmbeddedHeader} {fields.Replace('^', ' ')}", nested: false);
                case FieldKind.AnyPacket:
                    var embedded = matches[currentIndex++];
                    if (embedded == "-1")
                    {
                        return null;
                    }

                    if (embedded.StartsWith('#'))
                    {
                        return Read(embedded, nested: true);
                    }

                    // Its fields are still joined with '^'.
                    var bare = Read($"#{embedded}", nested: true);
                    if (bare is PacketBase written)
                    {
                        written.IsWrittenWithoutHash = true;
                    }

                    return bare;
                case FieldKind.SubPacket:
                    return DeserializeSubPacket(field, ref matches, ref currentIndex, isMaxIndex);
                // An optional field that is null is left off the line, so a -1 there is the value itself.
                case FieldKind.Value when field.Index.IsOptional && matches[currentIndex] == "-1"
                    && field.Underlying is { IsPrimitive: true } underlying:
                    currentIndex++;
                    return Convert.ChangeType(-1, underlying, CultureInfo.InvariantCulture);
                default:
                    return DeserializeDefault(field, matches[currentIndex++]);
            }
        }

        private object? DeserializeSubPacket(PacketField field, ref string[] matches, ref int currentIndex, bool isMaxIndex)
        {
            // A field typed with a family of packets sharing one header (e_info) has nothing to say which
            // one it holds, so it is skipped rather than read as the wrong one.
            if ((CreatorOf(field.Type) ?? (_packetDeserializerDictionary.TryGetValue(field.Type.Name, out var named) ? named : null)) is not { } dic)
            {
                currentIndex++;
                return null;
            }

            var layout = field.Layout;
            var subPacketSeparator = field.SubPacketSeparator;
            // The serializer joins a header-less sub-packet's fields with spaces unless it names a separator;
            // a client line can still join them with dots.
            if (subPacketSeparator == " " || (subPacketSeparator == null && !layout.HasHeader
                && !(currentIndex < matches.Length && layout.IsJoined(matches[currentIndex], "."))))
            {
                if (field.Index.IsOptional && (currentIndex >= matches.Length || matches[currentIndex].Length == 0))
                {
                    return null;
                }

                return DeserializeFields(dic, ref matches, ref currentIndex, hasHeader: false, inLine: true, lastInLine: isMaxIndex);
            }

            // Texts joined by a separator that is not a space, ending the line, each keep their spaces.
            var joinedTexts = isMaxIndex && !layout.HasHeader && subPacketSeparator is { Length: > 0 }
                && subPacketSeparator.All(char.IsWhiteSpace) && subPacketSeparator != " ";

            // An absent sub-packet is written as a lone -1 in place of its joined fields; joined texts are absent
            // only when the -1 is all that is left of the line, since a text may itself start with -1.
            if (subPacketSeparator is { Length: > 0 } && matches[currentIndex] == "-1" && layout.Fields.Length > 1
                && (!joinedTexts || currentIndex == matches.Length - 1))
            {
                currentIndex++;
                return null;
            }

            if (joinedTexts)
            {
                var texts = string.Join(' ', matches, currentIndex, matches.Length - currentIndex)
                    .Split(subPacketSeparator, layout.Fields.Length);
                currentIndex = matches.Length;
                return DeserializeIPacket(dic, texts, 0, false);
            }

            var subPacketContent = matches[currentIndex].Replace(subPacketSeparator ?? (layout.HasHeader ? "^" : "."), " ");
            // A value field with its own separator ("vnum.current/total") is split on that one too.
            foreach (var fieldSeparator in layout.ValueSeparators)
            {
                subPacketContent = subPacketContent.Replace(fieldSeparator, " ");
            }

            var packet = DeserializeIPacket(dic, subPacketContent, false, false);
            currentIndex++;
            return packet;
        }

        private object? DeserializeList(PacketField field, string[] matches, ref int currentIndex, bool isMaxIndex, int reserved)
        {
            var subType = field.RequiredElementType;
            var packetIndexAttribute = field.Index;
            var isPacketList = typeof(IPacket).IsAssignableFrom(subType);
            var listSeparator = packetIndexAttribute.SpecialSeparator ?? ".";
            var length = packetIndexAttribute is PacketListIndexAttribute listIndex ? listIndex.Length : 0;
            var untilLastToken = false;
            var lastToken = matches.Length;
            if (packetIndexAttribute is PacketListIndexAttribute { MinusOneWhenEmpty: true }
                && currentIndex < matches.Length && matches[currentIndex] == "-1")
            {
                currentIndex++;
                return field.FillList(Array.Empty<object?>());
            }

            string[]? splited = null;

            if (length < 0)
            {
                var count = matches[currentIndex + length];
                if (!int.TryParse(count, NumberStyles.Integer, CultureInfo.InvariantCulture, out length))
                {
                    return new Unreadable(field);
                }
            }
            else
            {
                // For sub-packet lists, SpecialSeparator names the separator inside each sub-packet, and the items are
                // tokenised by the outer packet's whitespace unless ListSeparator names another; items whose fields are
                // spaced out are counted by their token span. For value lists, SpecialSeparator is the item
                // separator, "." by default.
                var separator = (packetIndexAttribute as PacketListIndexAttribute)?.ListSeparator
                    ?? (isPacketList
                        ? packetIndexAttribute.SpecialSeparator is { Length: > 0 } spaced && string.IsNullOrWhiteSpace(spaced) ? " " : null
                        : packetIndexAttribute.SpecialSeparator ?? ".");

                if (separator?.Length == 0)
                {
                    // A list written with no separator holds one character per item ("011").
                    splited = matches[currentIndex].Select(character => character.ToString()).ToArray();
                    length = splited.Length;
                }
                else if (isMaxIndex && string.IsNullOrWhiteSpace(separator))
                {
                    // A client line can end with a space, which would otherwise read as one more empty item.
                    while (lastToken > currentIndex && matches[lastToken - 1].Length == 0)
                    {
                        lastToken--;
                    }

                    // Sub-packets whose fields are space-separated span several tokens each (exc_list's "type slot
                    // amount"), and an absent one only its "-1", so the items run to the end of the line.
                    untilLastToken = isPacketList;
                    length = lastToken - currentIndex;
                }

                if (!string.IsNullOrWhiteSpace(separator))
                {
                    splited = matches[currentIndex].Split(separator, StringSplitOptions.RemoveEmptyEntries);
                    length = splited.Length;
                }
                else if (length == 0 && !isMaxIndex && separator == null && isPacketList)
                {
                    // A list followed by other fields runs while its items look like this sub-packet, or are
                    // the "-1" of an empty entry.
                    // It leaves the required fields after it their tokens.
                    var end = currentIndex;
                    while (end < matches.Length - reserved
                        && (matches[end] == "-1" || field.ElementLayout.IsJoined(matches[end], listSeparator)))
                    {
                        end++;
                    }

                    length = end - currentIndex;
                }
                else if (length == 0 && !isMaxIndex && separator == " ")
                {
                    // A space-separated list followed by other fields leaves their tokens to them; a list of values
                    // also stops at the first token that is not one.
                    var available = matches.Length - currentIndex - reserved;
                    if (isPacketList)
                    {
                        var subPacketCreator = CreatorOf(subType);
                        length = subPacketCreator == null ? 0 : Math.Max(0, available / subPacketCreator.Layout.TokenSpan);
                    }
                    else
                    {
                        var end = currentIndex;
                        while (end < currentIndex + available && long.TryParse(matches[end], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                        {
                            end++;
                        }

                        // An optional marker after the list is written like one more of its values.
                        if (end > currentIndex && end == currentIndex + available && field.OptionalMarkerAfter is { } marker
                            && Enum.TryParse(marker, matches[end - 1], out var named) && Enum.IsDefined(marker, named))
                        {
                            end--;
                        }

                        length = end - currentIndex;
                    }
                }
            }

            if (length <= 0)
            {
                return null;
            }

            // A count is read from the line, so it never reserves more than the line can hold.
            var list = new List<object?>(Math.Min(length, splited?.Length ?? Math.Max(0, matches.Length - currentIndex)));
            if (isPacketList)
            {
                if (ReadPackets(field, list, splited, matches, ref currentIndex, length, untilLastToken ? lastToken : -1) is { } failure)
                {
                    return failure;
                }
            }
            else
            {
                var itemType = Nullable.GetUnderlyingType(subType) ?? subType;
                for (var i = 0; i < length; i++)
                {
                    var token = splited != null ? splited[i] : matches[currentIndex + i];
                    if (!long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                    {
                        return new Unreadable(field);
                    }

                    if (value == -1)
                    {
                        list.Add(null);
                    }
                    else if (Fits(value, itemType))
                    {
                        list.Add(Convert.ChangeType(value, itemType, CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        return new Unreadable(field);
                    }
                }

                currentIndex += splited != null ? 1 : length;
            }

            return field.FillList(list);
        }

        // Reads a list's sub-packets: one per part of the token when the list has its own separator, otherwise from
        // the line's tokens, where an item is its "-1" when absent, one token when its fields are joined, or one
        // token per field. With lastToken set, the items run to that token rather than to a count.
        private Unreadable? ReadPackets(PacketField field, List<object?> list, string[]? splited, string[] matches, ref int currentIndex,
            int length, int lastToken)
        {
            var listSeparator = field.Index.SpecialSeparator ?? ".";
            if (CreatorOf(field.RequiredElementType) is not { } creator)
            {
                currentIndex += splited != null ? 1 : 0;
                return null;
            }

            var position = currentIndex;
            for (var i = 0; lastToken >= 0 ? position < lastToken : i < length; i++)
            {
                // A count can promise more items than the line holds.
                if (splited == null && position >= matches.Length)
                {
                    break;
                }

                var token = splited != null ? splited[i] : matches[position];
                string[] tokens;
                object item;
                if (token == "-1")
                {
                    list.Add(null);
                    position++;
                    continue;
                }

                // With a separator of its own, an item is always one token: a lone value is an item whose
                // optional fields are absent ("ski" lists "200 671|3").
                if (splited != null || field.ElementLayout.IsJoined(token, listSeparator)
                    || !string.IsNullOrWhiteSpace(field.Index.SpecialSeparator))
                {
                    tokens = field.ElementLayout.IsJoined(token, listSeparator)
                        ? SplitJoined(token, creator.Layout, listSeparator)
                        : Tokenize(new[] { token });
                    position++;
                    item = DeserializeIPacket(creator, tokens, 0, false);
                }
                else
                {
                    var itemEnd = Math.Min(position + creator.Layout.TokenSpan, matches.Length);
                    tokens = Tokenize(matches[position..itemEnd]);
                    position = itemEnd;
                    // Read in line so that a field joined to the one before it is split off its token.
                    var start = 0;
                    item = DeserializeFields(creator, ref tokens, ref start, hasHeader: false, inLine: true, lastInLine: true);
                }

                if (item is Unreadable failure)
                {
                    return failure;
                }

                list.Add(item);
            }

            currentIndex = splited != null ? currentIndex + 1 : position;
            return null;
        }

        // Splits a sub-packet written as one token into a token per field. When the line carries fewer fields
        // than the class, the optional ones are the ones left out, latest first, and read as absent.
        private static string[] SplitJoined(string token, PacketLayout layout, string listSeparator)
        {
            var fields = layout.Fields;
            var parts = new List<string>(fields.Length);
            var rest = token;
            for (var index = 1; index < fields.Length; index++)
            {
                var separator = fields[index].Index.SpecialSeparator ?? listSeparator;
                var at = separator.Length == 0 ? -1 : rest.IndexOf(separator, StringComparison.Ordinal);
                if (at < 0)
                {
                    break;
                }

                parts.Add(rest[..at]);
                rest = rest[(at + separator.Length)..];
            }

            parts.Add(rest);
            var absent = 0;
            var absentFrom = fields.Length;
            for (var index = fields.Length - 1; index >= 0 && fields.Length - absent > parts.Count; index--)
            {
                if (fields[index].Index.IsOptional)
                {
                    absent++;
                    absentFrom = index;
                }
            }

            var tokens = new List<string>(fields.Length);
            var next = 0;
            for (var index = 0; index < fields.Length && next < parts.Count; index++)
            {
                tokens.Add(index >= absentFrom && fields[index].Index.IsOptional
                    ? fields[index].Type == typeof(string) ? "-" : string.Empty
                    : parts[next++]);
            }

            return Tokenize(tokens.ToArray());
        }

        private static object? DeserializeEnum(PacketField field, string value) =>
            (value == "-1" && field.MinusOneIsDefault) || IsAbsentOptional(field, value)
                ? field.Default
                : Enum.TryParse(field.Underlying ?? field.Type, value, out var parsed) ? parsed : new Unreadable(field);

        // The client ends some packets with a separator, which leaves an empty last field.
        private static bool IsAbsentOptional(PacketField field, string value) =>
            value.Length == 0 && field.Underlying != null;

        private static object? DeserializeDefault(PacketField field, string value)
        {
            if ((value == "-1" && !field.Type.IsPrimitive) || IsAbsentOptional(field, value))
            {
                return field.Default;
            }

            var type = field.Underlying ?? field.Type;
            if (TryConvert(value, type, out var converted))
            {
                return converted;
            }

            return field.Index.EnumNames is { IsEnum: true } names && Enum.IsDefined(names, value)
                ? Convert.ChangeType(Enum.Parse(names, value), type, CultureInfo.InvariantCulture)
                : new Unreadable(field);
        }

        private static bool Fits(long value, Type type) => Type.GetTypeCode(type) switch
        {
            TypeCode.Byte => value is >= byte.MinValue and <= byte.MaxValue,
            TypeCode.SByte => value is >= sbyte.MinValue and <= sbyte.MaxValue,
            TypeCode.Int16 => value is >= short.MinValue and <= short.MaxValue,
            TypeCode.UInt16 => value is >= ushort.MinValue and <= ushort.MaxValue,
            TypeCode.Int32 => value is >= int.MinValue and <= int.MaxValue,
            TypeCode.UInt32 => value is >= uint.MinValue and <= uint.MaxValue,
            TypeCode.UInt64 => value >= 0,
            _ => true,
        };

        // Reads a value as Convert.ChangeType would, failing without throwing for the types fields use.
        private static bool TryConvert(string value, Type type, out object? converted)
        {
            const NumberStyles integer = NumberStyles.Integer;
            var culture = CultureInfo.InvariantCulture;
            bool read;
            (read, converted) = Type.GetTypeCode(type) switch
            {
                TypeCode.Byte => (byte.TryParse(value, integer, culture, out var number), number),
                TypeCode.SByte => (sbyte.TryParse(value, integer, culture, out var number), number),
                TypeCode.Int16 => (short.TryParse(value, integer, culture, out var number), number),
                TypeCode.UInt16 => (ushort.TryParse(value, integer, culture, out var number), number),
                TypeCode.Int32 => (int.TryParse(value, integer, culture, out var number), number),
                TypeCode.UInt32 => (uint.TryParse(value, integer, culture, out var number), number),
                TypeCode.Int64 => (long.TryParse(value, integer, culture, out var number), number),
                TypeCode.UInt64 => (ulong.TryParse(value, integer, culture, out var number), (object?)number),
                TypeCode.String => (true, value),
                _ => (false, null),
            };
            if (read || Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.UInt64)
            {
                return read;
            }

            if (type == typeof(HundredthsAngle))
            {
                read = HundredthsAngle.TryParse(value, out var angle);
                converted = angle;
                return read;
            }

            try
            {
                converted = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                return false;
            }
        }

        private static string? DeserializeString(string[] matches, ref int currentIndex, bool isMaxIndex)
        {
            if (isMaxIndex)
            {
                var rest = string.Join(' ', matches, currentIndex, matches.Length - currentIndex);
                currentIndex = matches.Length - 1;
                return rest;
            }

            if (matches[currentIndex] == "-")
            {
                currentIndex++;
                return null;
            }

            return matches[currentIndex++];
        }
    }
}
