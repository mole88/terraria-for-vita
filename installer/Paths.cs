using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Runtime.InteropServices;
using System.Text;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

internal static class Paths
{
    internal static string App => Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
    internal static string Profile { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TVI");
    // The Vita compiler takes paths in the ANSI code page: a user name in another alphabet is lost there. Spaces and
    // shell characters break rules of the SDK. Such a profile works in a private folder of ProgramData.
    internal static bool Plain(string path) => Regex.IsMatch(path, @"^[A-Za-z]:[A-Za-z0-9_.\\-]+$");
    internal static string Cache { get; } = Plain(Profile) ? Profile : Common() ?? Profile;
    static string? Common()
    {
        try
        {
            var user = WindowsIdentity.GetCurrent().User!;
            string root = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string path = Path.Combine(root, "TVI-" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(user.Value)))[..8]);
            var admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
            var system = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
            var folder = new DirectoryInfo(path);
            if (!folder.Exists)
            {
                var access = new DirectorySecurity();
                access.SetAccessRuleProtection(true, false);
                foreach (var sid in new[] { user, admins, system })
                    access.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl,
                        InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                folder.Create(access);
            }
            var owner = folder.GetAccessControl().GetOwner(typeof(SecurityIdentifier));
            return Plain(path) && (user.Equals(owner) || admins.Equals(owner)) ? path : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or SystemException) { return null; }
    }
    internal static string Reports => Path.Combine(Cache, "Reports");
    internal static string Hash(string file)
    {
        using var s = File.OpenRead(file);
        return Convert.ToHexStringLower(SHA256.HashData(s));
    }
    internal static string Full(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !Path.IsPathRooted(path) ||
            path.StartsWith('\\') || path.StartsWith('/') || path.AsSpan(2).Contains(':'))
            throw new Problem("Choose a local folder on a fixed drive.");
        string p = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        if (Path.GetPathRoot(p) == p || new DriveInfo(p[..3]).DriveType != DriveType.Fixed ||
            p.Split('\\').Any(s => s.EndsWith('.') || s.EndsWith(' ')))
            throw new Problem("Choose a local folder, not a drive root or network path.");
        Check(p);
        return p;
    }
    internal static void Check(string path)
    {
        for (string? p = path; p != null; p = Path.GetDirectoryName(p))
        {
            try
            {
                if ((File.GetAttributes(p) & FileAttributes.ReparsePoint) != 0)
                    throw new Problem("Linked folders, junctions and cloud placeholders cannot be used.");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
    }
    internal static IEnumerable<string> Files(string directory, CancellationToken token)
    {
        Check(directory);
        var options = new EnumerationOptions { RecurseSubdirectories = false, AttributesToSkip = 0, IgnoreInaccessible = false };
        var dirs = new Stack<string>();
        dirs.Push(directory);
        while (dirs.Count != 0)
        foreach (var path in Directory.EnumerateFileSystemEntries(dirs.Pop(), "*", options))
        {
            token.ThrowIfCancellationRequested();
            var attr = File.GetAttributes(path);
            if ((attr & FileAttributes.ReparsePoint) != 0) throw new Problem("A linked file or folder was found.");
            if ((attr & FileAttributes.Directory) != 0) dirs.Push(path);
            else yield return path;
        }
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern uint GetLongPathName(string shortName, StringBuilder longName, uint size);
    static string Expand(string path)
    {
        var result = new StringBuilder(32768);
        if (GetLongPathName(path, result, (uint)result.Capacity) > 0) return result.ToString();
        string? parent = Path.GetDirectoryName(path);
        if (parent == null || Directory.Exists(path) || File.Exists(path)) return path;
        return Path.Combine(Expand(parent), Path.GetFileName(path));
    }
    internal static bool Overlap(string a, string b)
    {
        string left = Expand(a).TrimEnd('\\') + "\\", right = Expand(b).TrimEnd('\\') + "\\";
        return left.StartsWith(right, StringComparison.OrdinalIgnoreCase) || right.StartsWith(left, StringComparison.OrdinalIgnoreCase);
    }
    internal static void RequireSpace(params (string Path, long MiB)[] requests)
    {
        foreach (var group in requests.GroupBy(x => Path.GetPathRoot(x.Path)!, StringComparer.OrdinalIgnoreCase))
            if (new DriveInfo(group.Key).AvailableFreeSpace < group.Sum(x => x.MiB) * 1048576L)
                throw new Problem($"Not enough space on {group.Key} Free at least {group.Sum(x => x.MiB) / 1024.0:0.0} GB for this step.", "DiskFull");
    }
    internal static void Writable(string root)
    {
        Check(root);
        Directory.CreateDirectory(root);
        using var probe = new FileStream(Path.Combine(root, ".tvi-probe-" + Guid.NewGuid().ToString("N")),
            FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
        probe.WriteByte(1);
    }
    internal static void Unpack(string zip, string expected, string target, CancellationToken token)
    {
        Check(zip); Check(target);
        using var input = File.OpenRead(zip);
        if (Convert.ToHexStringLower(SHA256.HashData(input)) != expected)
            throw new Problem("A bundled archive failed its SHA-256 check. Extract a fresh copy of the installer.", "ArchiveMismatch");
        input.Position = 0;
        using var z = new ZipArchive(input, ZipArchiveMode.Read);
        Directory.CreateDirectory(target);
        foreach (var member in z.Entries)
        {
            token.ThrowIfCancellationRequested();
            string path = Path.GetFullPath(Path.Combine(target, member.FullName));
            if (member.FullName.Contains(':') || !path.StartsWith(target + "\\", StringComparison.OrdinalIgnoreCase))
                throw new Problem("Unsafe archive path.");
            Check(path);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            // ZIP timestamps are local to the packager. Future inputs make Ninja rerun CMake.
            using var source = member.Open();
            using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            source.CopyTo(output);
        }
    }
    internal static string Runtime(CancellationToken token, Action<string>? progress=null)
    {
        var cacheRoot = Cache;
        string table = Path.Combine(App, "native.hashes.json");
        Check(table);
        var bytes = File.ReadAllBytes(table);
        if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != Pin.Table)
            throw new Problem("The tool manifest is damaged. Extract a clean copy of the installer.", "ManifestMismatch");
        var files = JsonSerializer.Deserialize<Dictionary<string, string>>(bytes)!;
        bool Good(string dir)
        {
            int n = 0;
            foreach (var path in Files(dir, token))
            {
                string key = Path.GetRelativePath(dir, path).Replace('\\','/');
                if (!files.TryGetValue(key, out var sha) || Hash(path) != sha) return false;
                n++;
            }
            return n == files.Count;
        }
        string dest = Path.Combine(cacheRoot, "T" + Pin.Runtime[..12]);
        Check(dest);
        string archive = Path.Combine(App, "native.zip");
        Check(archive);
        if (Directory.Exists(dest) && Good(dest))
        {
            if (Hash(archive) != Pin.Runtime) throw new Problem("The bundled tool archive is damaged. Extract a clean copy.", "ArchiveMismatch");
            return dest;
        }
        string stage = Path.Combine(cacheRoot, ".tvi-" + Guid.NewGuid().ToString("N")[..12]);
        if (Directory.Exists(stage)) throw new Problem("The cache is busy. Please retry.");
        Directory.CreateDirectory(stage);
        bool owned = true;
        try
        {
            Unpack(archive, Pin.Runtime, stage, token);
            if (File.Exists(Path.Combine(stage,"provision.py")))
            {
                var cmd = Engine.Command(Path.Combine(stage,"python/python.exe"), stage, stage,
                    "-I", "-S", "-B", Path.Combine(stage,"provision.py"));
                int exit = Engine.Child(cmd, line => {
                    if (Regex.IsMatch(line, @"^\d+/\d+$"))
                        progress?.Invoke($"Downloading build tools ({line})");
                },token).GetAwaiter().GetResult();
                if (exit != 0)
                    throw new Problem(exit switch {
                        11 => "Not enough disk space for the build tools. Free some space and retry.",
                        12 => "An antivirus or another program blocked a build tool. Look at the protection history, then retry.",
                        13 => "Windows could not verify the certificate of GitHub or PyPI. Check the date and time, then retry.",
                        15 => "A downloaded build tool is damaged. Retry. A proxy or an antivirus may change downloads.",
                        _ => "Could not install build tools. Check your connection to GitHub and PyPI, then retry."
                    }, $"Provision-{exit}");
            }
            if (!Good(stage)) throw new Problem("A native tool failed verification.", "ToolMismatch");
            token.ThrowIfCancellationRequested();
            Check(dest);
            if (Directory.Exists(dest)) Directory.Move(dest, dest + ".damaged-" + Guid.NewGuid().ToString("N")[..8]);
            Directory.Move(stage, dest);
            owned=false;
            return dest;
        }
        finally { if (owned) Engine.CleanupOwn(cacheRoot,stage); }
    }
}
