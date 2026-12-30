using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261231Cl 追加: check_for_updates。新しい版があるかどうかだけを答える (作者の決定 12-21)。ダウンロードと更新はしない。
/// 判定は画面の「更新の確認」と同じ <see cref="ProgramUpdates.Check"/></summary>
internal static class CheckForUpdates
{
    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("check_for_updates", "Check for a newer ReciPro",
            "Tells whether a newer version of ReciPro has been released: the version in use and, if there is a newer one, its number and release page. " +
            "Reads one public file on GitHub; nothing about the user or their crystals is sent. It never downloads or installs anything. Call it only when the user asks about the version or an update.",
            """{ "type": "object", "properties": {}, "additionalProperties": false }""", readOnly: true, idempotent: true, openWorld: true),
        async (args, ct) =>
        {
            // portable: true = インストーラの有無は調べず、リリースのページを返す
            var (title, message, newer, url, _) = await Task.Run(() => ProgramUpdates.Check(Version.Software, Version.VersionAndDate, portable: true), ct);
            if (title == "Error!")
                throw new McpToolException(new McpError("UPDATE_CHECK_FAILED", "The latest version could not be read from GitHub.", Suggestion: "Check the internet connection and try again.", Retryable: true));
            string current = Version.VersionAndDate[3..8], latest = newer ? Regex.Match(message, @"\d+\.\d+").Value : null;
            return McpTools.Ok(new JsonObject { ["current_version"] = current, ["update_available"] = newer, ["latest_version"] = latest, ["release_page"] = newer ? url : null },
                newer ? $"ReciPro {latest} is available (the version in use is {current}): {url}\nTo update, the user quits the AI assistant and then uses Help > Check for updates in ReciPro, or the release page."
                    : $"ReciPro {current} is in use. There is no newer version.");
        },
        []);
}
