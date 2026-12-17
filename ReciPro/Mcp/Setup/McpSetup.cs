using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace ReciPro.Mcp.Setup;

// 261213Ch 追加
internal enum Client { ClaudeCode, Codex, Desktop }
internal enum SetupState { Missing, Multiple, Invalid, Conflict, Add, Update, Registered }

// 261213Ch 追加。元のバイト列は確認から書き込みまでだけ保持。例外に内容を含めない。
internal sealed record SetupPlan(Client Client, SetupState State, string FileName = null, string Current = null,
    string Exe = null, byte[] Original = null, byte[] Proposed = null, bool CanRegister = false, bool CanRemove = false);

// 261213Ch 追加
internal static class McpSetup
{
    // 261213Ch 追加。試験用のルートを指定した場合は実環境を探索しない。
    private static string Find(Client client, string home)
    {
        home ??= Environment.GetEnvironmentVariable("RECIPRO_MCP_SETUP_HOME");
        if (home != null && !Path.IsPathFullyQualified(home)) throw new InvalidDataException();
        string profile = home ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (client == Client.ClaudeCode)
            return Path.Combine(home ?? Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR") ?? profile, ".claude.json");
        if (client == Client.Codex)
            return Path.Combine(home == null && Environment.GetEnvironmentVariable("CODEX_HOME") is string dir
                ? dir : Path.Combine(profile, ".codex"), "config.toml");

        string roaming = home != null ? Path.Combine(home, "AppData", "Roaming") :
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string local = home != null ? Path.Combine(home, "AppData", "Local") :
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        const string name = "claude_desktop_config.json";
        var candidates = new List<string> { Path.Combine(roaming, "Claude", name) };
        foreach (var folder in new[] { "Packages", "Claude-Data" })
        {
            var root = Path.Combine(local, folder);
            if (!SafePath(root, true)) continue;
            foreach (var sub in Directory.EnumerateDirectories(root))
            {
                var family = Path.GetFileName(sub);
                if (!family.StartsWith("Claude_", StringComparison.OrdinalIgnoreCase) &&
                    !family.StartsWith("AnthropicPBC.Claude_", StringComparison.OrdinalIgnoreCase)) continue;
                candidates.Add(folder == "Packages" ? Path.Combine(sub, "LocalCache", "Roaming", "Claude", name) : Path.Combine(sub, name));
            }
        }
        var found = candidates.Where(p => SafePath(p)).ToArray();
        return found.Length > 1 ? "" : found.FirstOrDefault();
    }

    // 261213Ch 追加。先祖から順に調べる。存在しない場合とアクセス拒否を区別する。
    private static bool SafePath(string path, bool directory = false)
    {
        if (!Path.IsPathFullyQualified(path) || !char.IsAsciiLetter(path[0]) || path[1] != ':' ||
            new DriveInfo(path[..3]).DriveType == DriveType.Network)
            throw new InvalidDataException();
        string part = path[..3];
        try
        {
            foreach (var segment in Path.GetFullPath(path)[3..].Split(Path.DirectorySeparatorChar))
            {
                part = Path.Combine(part, segment);
                if ((File.GetAttributes(part) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException();
            }
            if (Directory.Exists(part) != directory) throw new InvalidDataException();
            return true;
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }

    // 261213Ch 追加。ZIP ビューアからの一時展開やデータ欠落時も古い登録は解除できる。
    // 261217Cl 変更: exe のパスのリンク (OneDrive で同期したデスクトップ・ドキュメントなど) は拒まない。
    // 書き換えるのは設定ファイルだけで、exe のパスは文字として書くだけのため。リンクの検査 (SafePath) は設定ファイルの側に残す。
    // 以前は SafePath(exe) が例外を投げ、Plan で 3 つのクライアントすべてが Invalid (安全に編集できません) になっていた。
    // 一時フォルダー・ネットワークの除外は、元のパスとリンクを解いた実体のパスの両方で見る (リンクの先が一時フォルダーや共有なら拒む)。
    internal static bool CanRegister(string exe)
    {
        if (string.IsNullOrEmpty(exe) || !string.Equals(Path.GetFileName(exe), "ReciPro.exe", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(exe) || !File.Exists(Path.Combine(Path.GetDirectoryName(exe), "AMCSD.cdb4"))) return false;
        string temp = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) + Path.DirectorySeparatorChar;
        //return !Path.GetFullPath(exe).StartsWith(temp, StringComparison.OrdinalIgnoreCase) && SafePath(exe);
        if (!Path.IsPathFullyQualified(exe)) return false; // 261217Cl 追加
        string full = Path.GetFullPath(exe), real = FinalPath(full, false), tempReal = FinalPath(temp, true); // 261217Cl 追加
        if (real == null || tempReal == null) return false; // 一時フォルダーの実体を解けなくても登録しない
        static bool Local(string p) => p.Length > 2 && char.IsAsciiLetter(p[0]) && p[1] == ':' && new DriveInfo(p[..3]).DriveType != DriveType.Network;
        static bool Under(string p, string dir) => dir != null &&
            p.StartsWith(Path.TrimEndingDirectorySeparator(dir) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        return Local(full) && Local(real) && !Under(full, temp) && !Under(real, temp) && !Under(full, tempReal) && !Under(real, tempReal);
    }

    // 261217Cl 追加。リンクを解いた実体のパス (先頭の \\?\ を除く。共有は \\server\share\… の形)。開けなければ null。
    private static string FinalPath(string path, bool directory)
    {
        using var handle = CreateFileW(path, 0, FileShare.ReadWrite | FileShare.Delete, IntPtr.Zero, FileMode.Open,
            directory ? 0x02000000u : 0u, IntPtr.Zero); // FILE_FLAG_BACKUP_SEMANTICS はフォルダーを開くのに要る
        if (handle.IsInvalid) return null;
        var buffer = new char[32768];
        uint n = GetFinalPathNameByHandleW(handle, buffer, (uint)buffer.Length, 0);
        if (n == 0 || n >= buffer.Length) return null;
        var s = new string(buffer, 0, (int)n);
        return s.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase) ? @"\\" + s[8..] : s.StartsWith(@"\\?\") ? s[4..] : s;
    }

    // 261217Cl 追加
    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(string name, uint access, FileShare share, IntPtr security,
        FileMode mode, uint flags, IntPtr template);

    // 261217Cl 追加
    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern uint GetFinalPathNameByHandleW(Microsoft.Win32.SafeHandles.SafeFileHandle file, [System.Runtime.InteropServices.Out] char[] buffer, uint length, uint flags);

    // 261213Ch 追加。状態表示と適用のプレビューを同じ規則で作る。
    internal static SetupPlan Plan(Client client, string exe, bool remove = false, string home = null)
    {
        try
        {
            string path = Find(client, home);
            if (path == "") return new(client, SetupState.Multiple);
            if (path == null || !SafePath(path)) return new(client, SetupState.Missing);
            var original = File.ReadAllBytes(path);
            bool allowed = !remove && CanRegister(exe);
            var proposed = Registration.Edit(original, client == Client.Codex, allowed ? exe : null, out var registration, remove);
            var old = registration.Command;
            var state = old == null ? SetupState.Add :
                string.Equals(old, exe, StringComparison.OrdinalIgnoreCase) ? SetupState.Registered : SetupState.Update;
            return new(client, state, path, old, remove ? null : exe, original, proposed, allowed, registration.CanRemove);
        }
        catch (RegistrationConflict) { return new(client, SetupState.Conflict); }
        catch (Exception) { return new(client, SetupState.Invalid); }
    }

    // 261213Ch 追加。控え付きの置換のみ。外部の変更を上書きするリトライや自動復旧はしない。
    internal static bool Apply(SetupPlan plan, out string backup, string home = null)
    {
        backup = null;
        string path = plan.FileName;
        if (plan.Original == null || plan.Proposed == null || path == null) return false;
        // 261213Ch 追加設定のある登録は、変更なしの解除成功としても扱わない。
        if (plan.Exe == null && plan.Current != null && !plan.CanRemove) return false;
        if (plan.Original == plan.Proposed) return plan.State == SetupState.Registered || plan.Exe == null;
        string temp = path + ".recipro-" + Guid.NewGuid().ToString("N") + ".tmp";
        bool created = false;
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            using var gate = new Mutex(false, @"Global\ReciPro.McpSetup." + identity.User.Value);
            try { if (!gate.WaitOne(0)) return false; }
            catch (AbandonedMutexException) { }
            try
            {
                if (Find(plan.Client, home) != path || !SafePath(path) || (plan.Exe != null && !CanRegister(plan.Exe))) return false;
                var acl = new FileSecurity();
                acl.SetAccessRuleProtection(true, false);
                acl.AddAccessRule(new FileSystemAccessRule(identity.User, FileSystemRights.FullControl, AccessControlType.Allow));
                using (var file = new FileInfo(temp).Create(FileMode.CreateNew, FileSystemRights.FullControl,
                    FileShare.None, 4096, FileOptions.None, acl))
                {
                    created = true;
                    file.Write(plan.Proposed);
                    file.Flush(true);
                }
                if (!File.ReadAllBytes(temp).AsSpan().SequenceEqual(plan.Proposed)) return false;
                string copy = path + ".recipro-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture);
                if (SafePath(copy) || !SafePath(path) || !SafePath(temp)) return false;
                // プレビューの全バイトを照合した直後に置換。控えも確認して最後の瞬間の競合を検出する。
                if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(plan.Original)) return false;
                backup = copy;
                File.Replace(temp, path, copy);
                created = false;
                var saved = File.ReadAllBytes(path);
                if (!saved.AsSpan().SequenceEqual(plan.Proposed) || !File.ReadAllBytes(copy).AsSpan().SequenceEqual(plan.Original))
                    return false;
                Registration.Edit(saved, plan.Client == Client.Codex, null, out var actual);
                return actual.Command == plan.Exe;
            }
            finally { gate.ReleaseMutex(); }
        }
        catch (Exception)
        {
            if (backup != null && !File.Exists(backup)) backup = null;
            return false;
        }
        finally
        {
            if (created)
                try { if (SafePath(temp)) File.Delete(temp); }
                catch (Exception) { }
        }
    }
}
