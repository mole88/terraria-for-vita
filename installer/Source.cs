using Microsoft.Win32;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

internal sealed class Problem(string message, string? code = null) : Exception(message)
{
    internal string? Code { get; } = code;
}

internal sealed record Source(string Folder, string Exe, string Version, string Store, string Edition)
{
    internal string Content => Path.Combine(Folder, "Content");
    internal string Description => $"{Store}  {Version}";
    internal static readonly JsonElement Editions = JsonDocument.Parse(
        Assembly.GetExecutingAssembly().GetManifestResourceStream("inputs.json")!).RootElement.GetProperty("editions");

    internal static bool Supported(string id) => id is "steam-1.4.6.2";

    internal static Source Inspect(string folder)
    {
        folder = Paths.Full(folder);
        var flat = Path.Combine(folder, "Terraria.exe");
        string exe = File.Exists(flat) ? flat : Editions.EnumerateObject().Where(e => Supported(e.Name))
            .Select(e => Path.Combine(folder, e.Name, "Terraria.exe")).FirstOrDefault(File.Exists)
            ?? throw new Problem("Select a folder containing Terraria.exe and Content.", "MissingExe");
        Paths.Check(exe);
        var info = FileVersionInfo.GetVersionInfo(exe);
        string version = $"{info.FileMajorPart}.{info.FileMinorPart}.{info.FileBuildPart}.{info.FilePrivatePart}";
        var hint = File.Exists(Path.Combine(folder, "steam_api.dll")) ||
            folder.Contains("steamapps", StringComparison.OrdinalIgnoreCase) || folder == Steam.Cache || folder == Steam.Earlier ? "Steam" : "PC";
        foreach (var e in Editions.EnumerateObject())
        {
            if (!Supported(e.Name) || e.Value.ValueKind != JsonValueKind.Object) continue;
            var expected = e.Value.GetProperty("terraria_exe");
            if (new FileInfo(exe).Length != expected.GetProperty("size").GetInt64()) continue;
            if (Paths.Hash(exe) != expected.GetProperty("sha256").GetString()) continue;
            return new(folder, exe, version, "Steam", e.Name);
        }
        return new(folder, exe, version, hint, "");
    }

    internal void Verify(Action<int> progress, CancellationToken token, Action<string>? trace = null)
    {
        if (!Supported(Edition))
            throw new Problem($"Terraria {Version} is not a verified copy. Select an unmodified Steam copy of Terraria 1.4.6.2.", "ExeMismatch");
        trace?.Invoke("Terraria.exe size and SHA-256 verified");
        if (!Directory.Exists(Content)) throw new Problem("The Content folder is missing.", "MissingContent");
        var spec = Editions.GetProperty(Edition);
        if (spec.TryGetProperty("optional_files", out var optional))
        foreach (var e in optional.EnumerateObject())
        {
            string f = Path.Combine(Path.GetDirectoryName(Exe)!, e.Value.GetProperty("relpath").GetString()!);
            Paths.Check(f);
            if (!File.Exists(f)) throw new Problem($"{e.Name} is missing. Use the complete, unmodified game folder.", $"Missing-{e.Name}");
            if ((new FileInfo(f).Length != e.Value.GetProperty("size").GetInt64() ||
                                   Paths.Hash(f) != e.Value.GetProperty("sha256").GetString()))
                throw new Problem($"{e.Name} was modified. Select a clean 1.4.6.2 copy.", $"Mismatch-{e.Name}");
            trace?.Invoke($"{e.Name} size and SHA-256 verified");
        }
        var c = spec.GetProperty("content");
        var files = Paths.Files(Content, token).Select(f => Path.GetRelativePath(Content, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal).ToArray();
        int expected = c.GetProperty("file_count").GetInt32();
        trace?.Invoke($"Content files {files.Length}, expected {expected}");
        if (files.Length != expected)
            throw new Problem("Content is incomplete or contains extra files. Use the complete, unmodified game folder.", "ContentCount");
        using var tree = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long total = 0;
        for (int i = 0; i < files.Length; i++)
        {
            token.ThrowIfCancellationRequested();
            string rel = files[i];
            using var stream = File.OpenRead(Path.Combine(Content, rel));
            total += stream.Length;
            tree.AppendData(Encoding.UTF8.GetBytes($"{Convert.ToHexStringLower(SHA256.HashData(stream))}  {rel}\n"));
            if (i % 128 == 0) progress(1 + i * 7 / files.Length);
        }
        string actual = Convert.ToHexStringLower(tree.GetHashAndReset());
        trace?.Invoke($"Content bytes {total}, SHA-256 {actual}");
        if (total != c.GetProperty("total_bytes").GetInt64() || actual != c.GetProperty("tree_sha256").GetString())
            throw new Problem("Content failed SHA-256 verification. Check that the EXE and assets are from the same unmodified release.", "ContentMismatch");
        trace?.Invoke("Content verified");
    }

    internal static IEnumerable<string> SteamLibraries(string root)
    {
        yield return root;
        string config = Path.Combine(root, "steamapps", "libraryfolders.vdf");
        if (!File.Exists(config)) yield break;
        foreach (Match m in Regex.Matches(File.ReadAllText(config), "\"(?:path|[0-9]+)\"\\s*\"([A-Za-z]:[^\"]+)\"", RegexOptions.IgnoreCase))
            yield return m.Groups[1].Value.Replace(@"\\", @"\");
    }

    internal static IEnumerable<string> SteamFolders(string root)
    {
        foreach (string lib in SteamLibraries(root).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            string apps = Path.Combine(lib, "steamapps");
            string depot = Path.Combine(apps, "content", "app_105600", "depot_105601");
            if (File.Exists(Path.Combine(depot, "Terraria.exe"))) yield return depot;
            string acf = Path.Combine(apps, "appmanifest_105600.acf");
            if (!File.Exists(acf)) continue;
            var match = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s*\"([^\"/\\\\:]+)\"", RegexOptions.IgnoreCase);
            if (!match.Success || match.Groups[1].Value is "." or "..") continue;
            string folder = Path.Combine(apps, "common", match.Groups[1].Value);
            if (File.Exists(Path.Combine(folder, "Terraria.exe"))) yield return folder;
        }
    }

    internal static IReadOnlyList<string> Find()
    {
        var list = new List<string>();
        string? val(string key, string property) => Registry.GetValue(key, property, null) as string;
        try
        {
            foreach (string copy in new[] { Steam.Cache, Steam.Earlier })
                if (File.Exists(Path.Combine(copy, "Terraria.exe"))) list.Add(copy);
            var steam = val(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath") ??
                        val(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath");
            if (!string.IsNullOrEmpty(steam)) list.AddRange(SteamFolders(steam));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
        return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }
}
