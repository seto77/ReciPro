using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Tomlyn;
using Tomlyn.Model;
using Tomlyn.Parsing;
using Tomlyn.Syntax;

namespace ReciPro.Mcp.Setup;

// 261213Ch 追加。既存の登録を自分のものと判断できない場合。内容を表示しない。
internal sealed class RegistrationConflict : Exception { }

// 261213Ch 追加。登録の編集だけを行う。文書全体を再シリアライズしない。
internal static class Registration
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private const string Name = "recipro";

    // 261213Ch 追加。exe が null なら検査のみ。変更後も文書全体を検査する。
    internal static byte[] Edit(byte[] original, bool toml, string exe, out (string Command, bool CanRemove) registration, bool remove = false)
    {
        int bom = original.AsSpan().StartsWith(Encoding.UTF8.Preamble) ? 3 : 0;
        var text = Utf8.GetString(original.AsSpan(bom));
        byte[] changed = toml ? EditToml(original, bom, text, exe, remove, out registration)
            : EditJson(original, bom, exe, remove, out registration);

        var current = registration.Command;
        if (current != null && (!Path.IsPathFullyQualified(current) || !char.IsAsciiLetter(current[0]) || current[1] != ':' ||
            !string.Equals(Path.GetFileName(current), "ReciPro.exe", StringComparison.OrdinalIgnoreCase) ||
            current.Any(char.IsControl) || current.Contains("${")))
            throw new RegistrationConflict();
        if (changed != original)
        {
            Edit(changed, toml, null, out var after);
            if (after.Command != (remove ? null : exe)) throw new InvalidDataException();
        }
        return changed;
    }

    // 261213Ch 追加。構文木の位置は UTF-16、終端は最後の文字を含む。
    private static byte[] EditToml(byte[] original, int bom, string text, string exe, bool remove, out (string Command, bool CanRemove) registration)
    {
        registration = default;
        var nl = text.Contains("\r\n") ? "\r\n" : "\n";
        var doc = SyntaxParser.ParseStrict(text, validate: true);
        var root = TomlSerializer.Deserialize<TomlTable>(text);
        string result;
        if (root.TryGetValue("mcp_servers", out var map) && map is not TomlTable)
            throw new InvalidDataException();
        if (map is TomlTable servers && servers.TryGetValue(Name, out var value))
        {
            if (value is not TomlTable entry ||
                !entry.TryGetValue("command", out var command) || command is not string path ||
                !entry.TryGetValue("args", out var args) || args is not TomlArray { Count: 1 } array ||
                array[0] is not "--mcp")
                throw new RegistrationConflict();
            // ドットキー、インライン表などは解除範囲が曖昧になるので通常の表だけを扱う。
            var table = doc.Tables.OfType<TableSyntax>().SingleOrDefault(t =>
                text[t.OpenBracket.Span.Start.Offset..(t.CloseBracket.Span.End.Offset + 1)] == "[mcp_servers.recipro]");
            if (table == null) throw new RegistrationConflict();
            var item = table.Items.SingleOrDefault(i => i.Key.ToString().Trim() == "command");
            if (item == null) throw new RegistrationConflict();
            // 261213Ch 下位表は宣言の前後によらず entry に含まれる。親表の command だけを更新する。
            registration = (path, entry.Count == 2 && table.Items.Count() == 2);
            if (remove && !registration.CanRemove) return original;
            if (remove)
            {
                // 見出しや各値の後のコメント、次の表の前の空行を巻き込まない。
                result = text;
                foreach (var row in table.Items.Reverse())
                {
                    int start = row.Span.Start.Offset, end = row.Value.Span.End.Offset + 1;
                    // args の値は "--mcp" だけなので、配列内の # は必ずコメント。
                    string comments = "";
                    if (row != item)
                        foreach (var line in text[start..end].Split('\n'))
                        {
                            int hash = line.IndexOf('#');
                            if (hash >= 0) comments += line[hash..] + "\n";
                        }
                    result = result[..start] + comments + result[end..];
                }
                result = result.Remove(table.OpenBracket.Span.Start.Offset,
                    table.CloseBracket.Span.End.Offset + 1 - table.OpenBracket.Span.Start.Offset);
            }
            else if (exe != null && !string.Equals(registration.Command, exe, StringComparison.OrdinalIgnoreCase))
                result = text[..item.Value.Span.Start.Offset] + Quote(exe) + text[(item.Value.Span.End.Offset + 1)..];
            else result = text;
        }
        else if (!remove && exe != null)
        {
            var separator = text.Length == 0 || text.EndsWith('\n') ? "" : nl;
            result = $"{text}{separator}[mcp_servers.recipro]{nl}command = {Quote(exe)}{nl}args = [\"--mcp\"]{nl}";
        }
        else result = text;
        return result == text ? original : [.. original.AsSpan(0, bom), .. Utf8.GetBytes(result)];
    }

    // 261213Ch 追加。JSON の位置は BOM を除いた UTF-8 のバイト数。
    private static byte[] EditJson(byte[] original, int bom, string exe, bool remove, out (string Command, bool CanRemove) registration)
    {
        registration = default;
        var bytes = original.AsSpan(bom);
        using var doc = JsonDocument.Parse(original.AsMemory(bom), new JsonDocumentOptions { AllowDuplicateProperties = false });
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException();
        bool hasMap = root.TryGetProperty("mcpServers", out var map);
        if (hasMap && map.ValueKind != JsonValueKind.Object) throw new InvalidDataException();
        int start = 0;
        if (hasMap) start = Member(bytes, "mcpServers").Value;
        if (hasMap && map.TryGetProperty(Name, out var server))
        {
            if (server.ValueKind != JsonValueKind.Object ||
                !server.TryGetProperty("command", out var cmd) || cmd.ValueKind != JsonValueKind.String ||
                !server.TryGetProperty("args", out var args) || args.ValueKind != JsonValueKind.Array ||
                args.GetArrayLength() != 1 || args[0].ValueKind != JsonValueKind.String || args[0].GetString() != "--mcp")
                throw new RegistrationConflict();
            // 261213Ch Claude の既定の type と空の env は従来どおり解除できる。
            registration = (cmd.GetString(), server.EnumerateObject().All(p =>
                p.Name is "command" or "args" ||
                (p.Name == "type" && p.Value.ValueKind == JsonValueKind.String && p.Value.GetString() == "stdio") ||
                (p.Name == "env" && p.Value.ValueKind == JsonValueKind.Object && !p.Value.EnumerateObject().Any())));
            if (remove && !registration.CanRemove) return original;
            var entry = Member(bytes[start..], Name);
            if (remove)
            {
                int first = start + entry.Key, last = start + entry.End;
                int next = last;
                while (next < bytes.Length && char.IsWhiteSpace((char)bytes[next])) next++;
                if (bytes[next] == ',')
                {
                    while (char.IsWhiteSpace((char)bytes[first - 1])) first--;
                    last = next + 1;
                }
                else
                {
                    int before = first - 1;
                    while (char.IsWhiteSpace((char)bytes[before])) before--;
                    if (bytes[before] == ',') first = before;
                }
                return [.. original.AsSpan(0, bom + first), .. bytes[last..]];
            }
            else if (exe != null && !string.Equals(registration.Command, exe, StringComparison.OrdinalIgnoreCase))
            {
                start += entry.Value;
                var slot = Member(bytes[start..], "command");
                return [.. original.AsSpan(0, bom + start + slot.Value), .. JsonSerializer.SerializeToUtf8Bytes(exe), .. bytes[(start + slot.End)..]];
            }
            return original;
        }
        else if (!remove && exe != null)
        {
            var target = hasMap ? map : root;
            if (!hasMap) start = bytes.IndexOf((byte)'{');
            int insert = start + 1;
            int next = insert;
            while (char.IsWhiteSpace((char)bytes[next])) next++;
            string space = Utf8.GetString(bytes[insert..next]);
            bool populated = target.EnumerateObject().Any();
            string prefix = populated ? space : space.Contains('\n') ? space + "  " : "";
            string value = "\"recipro\": {\"command\": " + JsonSerializer.Serialize(exe) + ", \"args\": [\"--mcp\"]}";
            if (!hasMap) value = "\"mcpServers\": {" + value + "}";
            return [.. original.AsSpan(0, bom + insert), .. Utf8.GetBytes(prefix + value + (populated ? "," : "")), .. bytes[insert..]];
        }
        return original;
    }

    // 261213Ch 追加。TOML の基本文字列。パスの非 ASCII 文字を UTF-8 のまま残す。
    private static string Quote(string path) =>
        "\"" + path.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    // 261213Ch 追加。指定オブジェクト直下のプロパティだけを UTF-8 の位置で特定する。
    private static (int Key, int Value, int End) Member(ReadOnlySpan<byte> json, string name)
    {
        var reader = new Utf8JsonReader(json);
        reader.Read();
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            int key = (int)reader.TokenStartIndex;
            bool match = reader.ValueTextEquals(name);
            reader.Read();
            int value = (int)reader.TokenStartIndex;
            reader.Skip();
            if (match) return (key, value, (int)reader.BytesConsumed);
        }
        throw new InvalidDataException();
    }
}
