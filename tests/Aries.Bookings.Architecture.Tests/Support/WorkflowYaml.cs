namespace Aries.Bookings.Architecture.Tests.Support;

/// <summary>A YAML node of the small subset GitHub workflow files here use.</summary>
public abstract record YamlNode;

public sealed record YamlScalar(string Value) : YamlNode;

public sealed record YamlSequence(IReadOnlyList<YamlNode> Items) : YamlNode;

public sealed record YamlMapping(IReadOnlyList<KeyValuePair<string, YamlNode>> Entries) : YamlNode
{
    public IEnumerable<string> Keys => Entries.Select(entry => entry.Key);

    public YamlNode? this[string key] => Entries.FirstOrDefault(entry => entry.Key == key).Value;
}

/// <summary>
/// Reads the YAML subset of <c>.github/workflows/*.yml</c> (no YAML package is referenced, architecture C12):
/// block mappings and sequences, <c>- key: value</c> items, flow sequences <c>[a, b]</c> and flow mappings
/// <c>{ k: v }</c> without nesting, plain and quoted scalars, block scalars <c>|</c> and <c>&gt;</c>, and comments.
/// Anything else (anchors, tags, tabs, multi-document files) throws, so a check never reads a file it misunderstood.
/// </summary>
public static class WorkflowYaml
{
    public static YamlMapping Load(string path)
    {
        var reader = new Reader(File.ReadAllLines(path));
        var root = reader.ParseDocument();
        return root as YamlMapping ?? throw new FormatException($"{path}: the document is not a mapping.");
    }

    private sealed class Reader(string[] lines)
    {
        private int position;

        public YamlNode ParseDocument()
        {
            if (!TryPeek(out var first))
            {
                throw new FormatException("The workflow file is empty.");
            }

            var node = ParseNode(first.Indent);
            if (TryPeek(out var rest))
            {
                throw new FormatException($"Line {rest.Number}: unexpected content at indent {rest.Indent}.");
            }

            return node;
        }

        private YamlNode ParseNode(int indent)
        {
            TryPeek(out var line);
            return IsSequenceItem(line.Text) ? ParseSequence(indent) : ParseMapping(indent);
        }

        private YamlMapping ParseMapping(int indent)
        {
            var entries = new List<KeyValuePair<string, YamlNode>>();
            while (TryPeek(out var line) && line.Indent == indent && !IsSequenceItem(line.Text))
            {
                position = line.Index + 1;
                var (key, value) = SplitKey(line);
                if (entries.Any(entry => entry.Key == key))
                {
                    throw new FormatException($"Line {line.Number}: duplicate key '{key}'.");
                }

                entries.Add(new(key, ParseValue(value, indent, line.Number)));
            }

            if (TryPeek(out var after) && after.Indent > indent)
            {
                throw new FormatException($"Line {after.Number}: unexpected indent {after.Indent} inside a mapping at {indent}.");
            }

            return new YamlMapping(entries);
        }

        private YamlSequence ParseSequence(int indent)
        {
            var items = new List<YamlNode>();
            while (TryPeek(out var line) && line.Indent == indent && IsSequenceItem(line.Text))
            {
                var rest = line.Text.Length > 1 ? line.Text[2..].TrimStart() : string.Empty;
                if (rest.Length == 0)
                {
                    position = line.Index + 1;
                    items.Add(TryPeek(out var child) && child.Indent > indent ? ParseNode(child.Indent) : new YamlScalar(string.Empty));
                }
                else if (LooksLikeMappingEntry(rest))
                {
                    // "- key: value" opens a mapping whose keys sit where "key" starts.
                    var itemIndent = indent + (line.Text.Length - rest.Length);
                    lines[line.Index] = new string(' ', itemIndent) + rest + TrailingComment(line);
                    items.Add(ParseMapping(itemIndent));
                }
                else
                {
                    position = line.Index + 1;
                    items.Add(ParseInlineValue(rest, line.Number));
                }
            }

            return new YamlSequence(items);
        }

        private YamlNode ParseValue(string value, int indent, int number)
        {
            if (value.Length == 0)
            {
                if (TryPeek(out var child) && (child.Indent > indent || (child.Indent == indent && IsSequenceItem(child.Text))))
                {
                    return ParseNode(child.Indent);
                }

                return new YamlScalar(string.Empty);
            }

            if (value is "|" or "|-" or "|+" or ">" or ">-" or ">+")
            {
                return ReadBlockScalar(value, indent);
            }

            return ParseInlineValue(value, number);
        }

        private static YamlNode ParseInlineValue(string value, int number)
        {
            if (value.StartsWith('&') || value.StartsWith('*') || value.StartsWith('!'))
            {
                throw new FormatException($"Line {number}: anchors, aliases and tags are not read here.");
            }

            if (value.StartsWith('['))
            {
                var inner = Inner(value, '[', ']', number);
                return new YamlSequence([.. SplitFlow(inner).Select(item => (YamlNode)new YamlScalar(Unquote(item, number)))]);
            }

            if (value.StartsWith('{'))
            {
                var inner = Inner(value, '{', '}', number);
                var entries = new List<KeyValuePair<string, YamlNode>>();
                foreach (var item in SplitFlow(inner))
                {
                    var colon = item.IndexOf(':', StringComparison.Ordinal);
                    if (colon <= 0)
                    {
                        throw new FormatException($"Line {number}: '{item}' is not a key: value pair.");
                    }

                    entries.Add(new(item[..colon].Trim(), new YamlScalar(Unquote(item[(colon + 1)..].Trim(), number))));
                }

                return new YamlMapping(entries);
            }

            return new YamlScalar(Unquote(value, number));
        }

        private YamlScalar ReadBlockScalar(string indicator, int parentIndent)
        {
            var content = new List<string>();
            var blockIndent = -1;
            while (position < lines.Length)
            {
                var raw = lines[position];
                if (raw.Trim().Length == 0)
                {
                    content.Add(string.Empty);
                    position++;
                    continue;
                }

                var lineIndent = raw.Length - raw.TrimStart(' ').Length;
                if (lineIndent <= parentIndent)
                {
                    break;
                }

                if (blockIndent < 0)
                {
                    blockIndent = lineIndent;
                }

                content.Add(raw.Length >= blockIndent ? raw[Math.Min(blockIndent, lineIndent)..] : raw.Trim());
                position++;
            }

            while (content.Count > 0 && content[^1].Length == 0)
            {
                content.RemoveAt(content.Count - 1);
            }

            var text = indicator.StartsWith('>')
                ? string.Join(' ', content.Select(line => line.Trim()).Where(line => line.Length > 0))
                : string.Join('\n', content);
            return new YamlScalar(indicator.EndsWith('-') ? text : text + "\n");
        }

        private bool TryPeek(out Line line)
        {
            for (var index = position; index < lines.Length; index++)
            {
                var raw = lines[index];
                if (raw.TrimStart(' ').StartsWith('\t'))
                {
                    throw new FormatException($"Line {index + 1}: tabs are not allowed for indentation.");
                }

                var text = StripComment(raw).TrimEnd();
                var trimmed = text.TrimStart(' ');
                if (trimmed.Length == 0)
                {
                    continue;
                }

                if (trimmed is "---" or "...")
                {
                    if (index == 0)
                    {
                        continue;
                    }

                    throw new FormatException($"Line {index + 1}: multi-document files are not read here.");
                }

                position = index;
                line = new Line(index, text.Length - trimmed.Length, trimmed, raw);
                return true;
            }

            position = lines.Length;
            line = default;
            return false;
        }

        private static (string Key, string Value) SplitKey(Line line)
        {
            var text = line.Text;
            var separator = KeySeparator(text);
            if (separator < 0)
            {
                throw new FormatException($"Line {line.Number}: expected 'key: value', found '{text}'.");
            }

            var key = Unquote(text[..separator].Trim(), line.Number);
            var value = text[(separator + 1)..].Trim();
            return (key, value);
        }

        private static bool LooksLikeMappingEntry(string text) => KeySeparator(text) > 0;

        /// <summary>The colon that ends a plain or quoted key: followed by a space or the end of the line.</summary>
        private static int KeySeparator(string text)
        {
            if (text.StartsWith('"') || text.StartsWith('\''))
            {
                var close = text.IndexOf(text[0], 1);
                return close > 0 && close + 1 < text.Length && text[close + 1] == ':' ? close + 1 : -1;
            }

            if (text.StartsWith('[') || text.StartsWith('{'))
            {
                return -1;
            }

            for (var index = 0; index < text.Length; index++)
            {
                if (text[index] == ':' && (index + 1 == text.Length || text[index + 1] == ' '))
                {
                    return index;
                }
            }

            return -1;
        }

        private static bool IsSequenceItem(string text) => text == "-" || text.StartsWith("- ", StringComparison.Ordinal);

        private static string StripComment(string raw)
        {
            var quote = '\0';
            for (var index = 0; index < raw.Length; index++)
            {
                var character = raw[index];
                if (quote != '\0')
                {
                    if (character == quote)
                    {
                        quote = '\0';
                    }
                }
                else if (character is '\'' or '"' && (index == 0 || raw[index - 1] is ' ' or ':' or '[' or '{' or ',' or '-'))
                {
                    quote = character;
                }
                else if (character == '#' && (index == 0 || raw[index - 1] == ' '))
                {
                    return raw[..index];
                }
            }

            return raw;
        }

        private string TrailingComment(Line line) => line.Raw[StripComment(line.Raw).Length..];

        private static string Inner(string value, char open, char close, int number)
        {
            if (!value.EndsWith(close))
            {
                throw new FormatException($"Line {number}: a flow collection must open and close on one line.");
            }

            var inner = value[1..^1];
            if (inner.Contains(open, StringComparison.Ordinal))
            {
                throw new FormatException($"Line {number}: nested flow collections are not read here.");
            }

            return inner;
        }

        private static IEnumerable<string> SplitFlow(string inner)
        {
            var parts = new List<string>();
            var quote = '\0';
            var braces = 0;
            var start = 0;
            for (var index = 0; index < inner.Length; index++)
            {
                var character = inner[index];
                if (quote != '\0')
                {
                    quote = character == quote ? '\0' : quote;
                }
                else if (character is '\'' or '"')
                {
                    quote = character;
                }
                else if (character == '{')
                {
                    braces++;
                }
                else if (character == '}')
                {
                    braces--;
                }
                else if (character == ',' && braces == 0)
                {
                    parts.Add(inner[start..index].Trim());
                    start = index + 1;
                }
            }

            parts.Add(inner[start..].Trim());
            return parts.Where(part => part.Length > 0);
        }

        private static string Unquote(string value, int number)
        {
            if (value.Length >= 2 && value[0] == '\'' && value[^1] == '\'')
            {
                return value[1..^1].Replace("''", "'", StringComparison.Ordinal);
            }

            if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
            {
                var inner = value[1..^1];
                if (inner.Contains('\\', StringComparison.Ordinal))
                {
                    throw new FormatException($"Line {number}: escapes in double-quoted scalars are not read here.");
                }

                return inner;
            }

            return value;
        }

        private readonly record struct Line(int Index, int Indent, string Text, string Raw)
        {
            public int Number => Index + 1;
        }
    }
}
