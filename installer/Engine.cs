using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

internal sealed record Step(string Title, int Percent, string Detail);
internal sealed class Engine(Action<Step> notify, CancellationToken token)
{
    internal string? Summary { get; private set; }
    internal string? LogName { get; private set; }
    static readonly string Version = typeof(Engine).Assembly.GetName().Version!.ToString(3);

    // The clipboard summary must never contain a command line, path, exception message, or arbitrary
    // text forwarded by a child process. The log may quote the last lines of a failed tool: see Quote.
    internal static bool TraceEvent(string[] parts) =>
        parts is ["TRACE", "ILSpy" or "Terraria" or "ReLogic" or "ExtractLibs" or "ExtractTables" or
                  "SeedWorld" or "PatchWorker" or "Bases" or "Retry" or "Edits" or "Generators" or
                  "Tables" or "Gameplay" or "Worldgen" or "Auxiliary" or "Languages" or "Manifest" or "CMake" or
                  "Ninja" or "PackVpk" or "StageVpk" or "Content" or "Music" or "CopiedInputs" or "VerifyVpk" or
                  "VerifyMusic" or "VerifyContent" or "Receipt" or
                  "regen" or "gen_npc_profile" or "gen_npc_state" or "gen_projectile_state" or
                  "gen_flex_wand" or "gen_golf_materials" or "gen_gore_sets" or "gen_inventory_data" or
                  "gen_item_derived" or "gen_l10n_ru" or "gen_liquid_death" or "gen_minecart_tables" or
                  "gen_mount_data" or "gen_player_equip_data" or "gen_player_tables" or "gen_tooltip_tables" or
                  "gen_sky_tables" or "make_livearea" or "lang_tsv" or "gen_world_names" or "gen_npc_strings" or
                  "extract_tile_tables" or "extract_tile_frame_tables" or "extract_wg_tables" or "gen_npc_names",
                  "Start" or "Seconds" or "Exit" or "OutOfMemory" or "Count" or "Pending" or
                  "GeneratorFailed" or "Verified", var n] && long.TryParse(n, out _);

    internal static string? FailureCode(string[] parts)
    {
        if (parts.Length is not (3 or 4) || parts[0] != "FAIL" ||
            !(Labels.ContainsKey(parts[1]) || parts[1] == "Preparing")) return null;
        if (parts[2] is not ("OutOfMemory" or "ProcessExit" or "DiskFull" or "AccessDenied" or
            "Blocked" or "LanguageMismatch" or "MissingOutput" or "OutputMismatch" or "ExeChanged" or "LibraryChanged" or
            "FileNotFoundError" or "PermissionError" or "FileExistsError" or "OSError" or
            "ValueError" or "RuntimeError" or "TypeError" or "IndexError" or "UnicodeEncodeError" or "MemoryError" or "KeyError" or "JSONDecodeError" or
            "UnicodeDecodeError" or "BadZipFile" or "ImportError" or "ModuleNotFoundError") &&
            PatchFailure(parts) == null) return null;
        if (parts.Length == 3) return parts[2];
        return long.TryParse(parts[3],out long number) ? $"{parts[2]}-{number}" : null;
    }

    internal static readonly Dictionary<string,string> Labels = new() {
        ["Libraries"] = "Reading game libraries", ["Decompile"] = "Preparing game source",
        ["Tables"] = "Extracting game tables", ["Patch"] = "Reconstructing native files",
        ["Translate"] = "Generating native code", ["Configure"] = "Preparing the Vita compiler",
        ["Compile"] = "Compiling for PS Vita", ["Package"] = "Packaging the VPK",
        ["Assets"] = "Converting textures, fonts and sounds",
        ["Music"] = "Converting music", ["Verify"] = "Verifying the VPK and data", ["Publish"] = "Checking the output"
    };
    internal static string? Advice(string? code) => code?.Split('-')[0] switch {
        "Blocked" => "An antivirus or a Windows policy blocked a file of the build. Look at the protection history, allow that file and retry.",
        "OutOfMemory" or "MemoryError" => "Out of memory. Close other apps and retry.",
        "DiskFull" => "The disk is full. Free some space and retry.",
        "AccessDenied" or "PermissionError" => "Another program holds a file of the build or access to it is denied. Pause backup and sync apps, then retry.",
        _ => null
    };

    // A second barrier after the worker: no folders, user or computer names in a quoted line.
    internal static string Quote(string line)
    {
        foreach (string name in new[] { Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.UserName,
                                        Environment.MachineName, Environment.UserDomainName })
            if (name.Length > 1)
                foreach (string spelling in new[] { name, name.Replace('\\', '/'), name.Replace(@"\", @"\\") })
                    line = Regex.Replace(line, @"(?<!\w)" + Regex.Escape(spelling) + @"(?!\w)", "<name>", RegexOptions.IgnoreCase);
        line = Regex.Replace(line, "(?:[A-Za-z]:|\\\\)[\\\\/][^\\s\"']*", m => "<path>/" + m.Value.Split('\\', '/')[^1]);
        line = new string(line.Select(c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();
        return line.Length > 200 ? line[..200] : line;
    }
    internal static bool Product(string name) => Regex.IsMatch(name, @"^[A-Za-z0-9_.+-]{1,80}$");
    internal static string? PatchFailure(string[] parts)
    {
        if (parts is ["FAIL", "Patch", "OutOfMemory"]) return "Out of memory. Close other apps and retry";
        if (parts is not ["FAIL", "Patch", var reason, var number] || !long.TryParse(number, out var n))
            return null;
        if (reason == "ProcessExit") return $"Process exit {n}";
        if (n is < 1 or > 278) return null;
        return reason switch {
            "BaseMismatch" => $"Generated input {n} differs from reference",
            "MissingBase" => $"Generator produced no input {n}",
            "MissingRecipe" => $"Missing edit {n}",
            "InvalidEdit" => $"Edit {n} failed verification",
            "FileError" => $"Cannot read or write file {n}",
            _ => null
        };
    }
    internal static ProcessStartInfo Command(string exe, string cwd, string kit, params string[] args)
    {
        var info = new ProcessStartInfo(exe) {
            WorkingDirectory = cwd, RedirectStandardOutput = true, RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false, CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var a in args) info.ArgumentList.Add(a);
        string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        foreach (var key in info.Environment.Keys.ToArray())
            if (key.StartsWith("DOTNET_", StringComparison.OrdinalIgnoreCase) || key.StartsWith("PYTHON", StringComparison.OrdinalIgnoreCase)
                || key.StartsWith("COMPLUS_", StringComparison.OrdinalIgnoreCase) || key.StartsWith("CMAKE_", StringComparison.OrdinalIgnoreCase)
                || key.StartsWith("CORECLR_", StringComparison.OrdinalIgnoreCase) || key is "CFLAGS" or "LDFLAGS" or "GCC_EXEC_PREFIX" or "LIBRARY_PATH" or "CPATH")
                info.Environment.Remove(key);
        info.Environment["PATH"] = $@"{kit}\dotnet;{kit}\cmake\bin;{kit}\vita\bin;{win}\System32;{win}";
        info.Environment["TVI_TOOLS"] = kit;
        info.Environment["PYTHONHOME"] = Path.Combine(kit, "python");
        info.Environment["PYTHONUTF8"] = "1";
        info.Environment["PYTHONDONTWRITEBYTECODE"] = "1";
        info.Environment["PYTHONNOUSERSITE"] = "1";
        info.Environment["DOTNET_ROOT"] = Path.Combine(kit, "dotnet");
        info.Environment["DOTNET_MULTILEVEL_LOOKUP"] = "0";
        info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        info.Environment["VITASDK"] = Path.Combine(kit, "vita").Replace('\\','/');
        return info;
    }
    internal static async Task<int> Child(ProcessStartInfo info, Action<string> onLine, CancellationToken cancel, Queue<string>? errorTail = null)
    {
        cancel.ThrowIfCancellationRequested();
        using var process = new Process { StartInfo = info };
        process.Start();
        process.StandardInput.Close();
        void Kill()
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
            catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
        }
        using var reg = cancel.Register(Kill);
        async Task Errors()
        {
            // Always read to the end, or a full pipe stops the child.
            while (await process.StandardError.ReadLineAsync() is string line)
            {
                if (errorTail == null || line.Trim().Length == 0) continue;
                errorTail.Enqueue(line);
                if (errorTail.Count > 12) errorTail.Dequeue();
            }
        }
        var errors = Errors();
        try
        {
            while (await process.StandardOutput.ReadLineAsync() is string line)
            {
                cancel.ThrowIfCancellationRequested();
                onLine(line);
            }
            await process.WaitForExitAsync();
            await errors;
            cancel.ThrowIfCancellationRequested();
            return process.ExitCode;
        }
        finally { Kill(); }
    }

    internal static void CheckOutput(string path)
    {
        Paths.Check(path);
        if (File.Exists(path)) throw new Problem("Select an output folder, not a file.");
        if (!Directory.Exists(path) || !Directory.EnumerateFileSystemEntries(path).Any()) return;
        var entries = Directory.EnumerateFileSystemEntries(path).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
        if (!entries.SequenceEqual(new[]{"INSTALL.txt", "terraria-native", "terraria.vpk"}))
            throw new Problem("Choose an empty folder. Other files will never be replaced.");
        foreach (var _ in Paths.Files(path,CancellationToken.None)) { }
        if (
            !Directory.Exists(Path.Combine(path,"terraria-native")) || !File.Exists(Path.Combine(path,"terraria.vpk")) ||
            !File.Exists(Path.Combine(path,"INSTALL.txt")) || !File.ReadLines(Path.Combine(path,"INSTALL.txt")).Take(1).Contains("Terraria for PlayStation Vita"))
            throw new Problem("Choose an empty folder. Other files will never be replaced.");
        static bool Holds(string folder, params string[] names) =>
            Directory.EnumerateFileSystemEntries(folder).Select(Path.GetFileName).Order(StringComparer.Ordinal).SequenceEqual(names);
        var data = Path.Combine(path,"terraria-native");
        if (!Holds(data,"steam-329") || !Holds(Path.Combine(data,"steam-329"),"content","music"))
            throw new Problem("This folder contains other data. Choose a new empty folder to protect your saves.");
    }
    internal static void Commit(string stage, string target)
    {
        CheckOutput(target);
        Paths.Check(stage);
        string backup = target + ".previous-" + Guid.NewGuid().ToString("N")[..8];
        bool old = Directory.Exists(target);
        bool empty = old && !Directory.EnumerateFileSystemEntries(target).Any();
        if (old) Directory.Move(target, backup);
        try { Directory.Move(stage, target); }
        catch
        {
            if (old && !Directory.Exists(target)) Directory.Move(backup, target);
            throw;
        }
        if (empty) { try { Directory.Delete(backup, false); } catch (IOException) { } }
    }
    // Only one installer runs at a time, so a temporary folder in the cache or beside the output is left by a killed run.
    internal static int CleanupOld(string folder)
    {
        int count = 0;
        if (Directory.Exists(folder)) foreach (string path in Directory.GetDirectories(folder, ".tvi-*"))
        {
            CleanupOwn(folder, path);
            if (!Directory.Exists(path)) count++;
        }
        return count;
    }
    internal static void CleanupOwn(string root, string path)
    {
        try
        {
            if (!Directory.Exists(path) || Path.GetDirectoryName(Path.GetFullPath(path)) != root ||
                !Regex.IsMatch(Path.GetFileName(path), @"^\.tvi-[0-9a-f]{12}$")) return;
            foreach (var _ in Paths.Files(path, CancellationToken.None)) { }
            Directory.Delete(path, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or Problem) { }
    }
    internal async Task Build(string folder, string output)
    {
        Summary = null;
        Paths.Writable(Paths.Reports);
        string id = Guid.NewGuid().ToString("N")[..12];
        LogName = id + ".log";
        string cache = "", parent = "", work = "", stage = "";
        string report = Path.Combine(Paths.Reports, id + ".json");
        bool ownStage = false, ownWork = false;
        var watch = Stopwatch.StartNew();
        var last = "Checking game files";
        string phase = "Source", operation = "", gameVersion = "unknown";
        int percentDone = 0, retries = 0;
        bool verified = false, memoryFailure = false;
        string product = "";
        string trees = "";
        using var log = new StreamWriter(Path.Combine(Paths.Reports, LogName), false, Encoding.UTF8) { AutoFlush = true };
        void Trace(string message) => log.WriteLine($"{watch.Elapsed:hh\\:mm\\:ss} {message}");
        void Memory()
        {
            try
            {
                var info = new Microsoft.VisualBasic.Devices.ComputerInfo();
                Trace($"RAM MiB available {info.AvailablePhysicalMemory >> 20}, total {info.TotalPhysicalMemory >> 20}");
            }
            catch (Exception) { Trace("RAM counters unavailable"); }
        }
        void Update(string title, int percent)
        {
            if (percent == percentDone && title == last && percent != 0) return;
            last = title;
            percentDone = percent;
            log.WriteLine($"{watch.Elapsed:hh\\:mm\\:ss} {percent,3}% {title}");
            notify(new(title, percent, $"{watch.Elapsed:hh\\:mm\\:ss} elapsed"));
        }
        try
        {
            Trace($"Installer {Version} Windows {Environment.OSVersion.Version} x64 UTC {DateTime.UtcNow:O}");
            Trace($"Native {Pin.Runtime} Source {Pin.Source} Table {Pin.Table}");
            Memory();
            var source = Source.Inspect(folder);
            gameVersion = source.Version;
            Trace($"Game {source.Description}");
            if (source.Edition.Length==0) source.Verify(_=>{},token,Trace);
            phase = "Folders";
            cache = Paths.Full(Paths.Cache);
            string target = Paths.Full(output);
            parent = Path.GetDirectoryName(target)!;
            if (Paths.Overlap(source.Folder, target) || Paths.Overlap(cache, target) || Paths.Overlap(Paths.App, target) ||
                (Paths.Overlap(cache, source.Folder) && !string.Equals(source.Folder, Steam.Cache, StringComparison.OrdinalIgnoreCase)))
                throw new Problem("Choose separate game, installer, cache and output folders. None can be inside another.", "Overlap");
            CheckOutput(target);
            if (CleanupOld(cache) + CleanupOld(parent) is > 0 and var old) Trace($"Removed {old} temporary folders of interrupted runs");
            Trace($"Free MiB cache {new DriveInfo(Path.GetPathRoot(cache)!).AvailableFreeSpace >> 20} output {new DriveInfo(Path.GetPathRoot(target)!).AvailableFreeSpace >> 20}");
            Paths.RequireSpace((cache, 5120), (target, 2048));
            Paths.Writable(cache);
            Paths.Writable(parent);
            work = Path.Combine(cache, ".tvi-" + id);
            stage = Path.Combine(parent, ".tvi-" + id);
            phase = "Source";
            Update(last, 0);
            source.Verify(n => Update("Checking game files", n), token,Trace);
            verified = true;
            phase = "Tools";
            Update("Checking native tools", 9);
            string kit = Paths.Runtime(token,progress: title=>Update(title,10));
            Trace("Native tool inventory verified");
            token.ThrowIfCancellationRequested();
            phase = "Preparing";
            Update("Preparing a separate workspace", 12);
            if (Directory.Exists(work) || Directory.Exists(stage)) throw new Problem("A workspace is already in use.");
            Directory.CreateDirectory(work);
            ownWork=true;
            string pub = Path.Combine(work, "src");
            Paths.Unpack(Path.Combine(Paths.App, "source.zip"), Pin.Source, pub, token);
            Trace("Source archive verified and unpacked");
            Directory.CreateDirectory(stage);
            ownStage=true;
            var cmd = Command(Path.Combine(kit,"python/python.exe"), pub, kit, "-u", Path.Combine(pub,"tools/installer/build.py"),
                              source.Edition, source.Exe, source.Content, stage, report);
            string? failureCode = null, patchFailure = null;
            int quoted = 0;
            var errors = new Queue<string>();
            int code = await Child(cmd, line => {
                var parts = line.Split('|');
                if (TraceEvent(parts))
                {
                    if (parts[2] is "Start" or "Count") operation = parts[1];
                    if (parts is [_, "Retry", "Count", _]) { retries++; product = ""; }
                    if (parts[2] == "OutOfMemory") { memoryFailure = true; Memory(); }
                    Trace($"{phase} {parts[1]} {parts[2]} {long.Parse(parts[3])}");
                }
                else if (parts is ["TREE", "terraria" or "relogic", var count, var hash] &&
                         int.TryParse(count, out var filesCount) && hash.Length == 64 && hash.All(char.IsAsciiHexDigit))
                {
                    Trace($"Decompiled {parts[1]} files {filesCount}, SHA-256 {hash}");
                    trees += $" {parts[1]}={hash[..12]}";
                }
                else if (parts is ["AT", var name] && Product(name))
                {
                    product = name;
                    Trace($"{phase} failed at {name}");
                }
                else if (line.StartsWith("LOG|", StringComparison.Ordinal))
                {
                    if (quoted++ < 60) Trace("  " + Quote(line[4..]));
                }
                else if (FailureCode(parts) is string failure)
                {
                    phase = parts[1];
                    failureCode = failure;
                    patchFailure = PatchFailure(parts);
                    Trace($"Failure {phase}: {patchFailure ?? failure}");
                }
                else if (parts.Length == 4 && parts[0] == "TVI" && Labels.TryGetValue(parts[1],out var label) &&
                    int.TryParse(parts[2],out int pct))
                {
                    if (phase != parts[1]) operation = "";
                    phase = parts[1];
                    if (phase is "Patch" or "Translate") Memory();
                    Update(label, Math.Clamp(pct,0,99));
                }
            }, token, errors);
            Trace($"Build worker exit {code}");
            // Python itself or an unexpected error of the worker. The traceback has our own source lines only.
            if (code != 0 && failureCode == null) foreach (string line in errors) Trace("  " + Quote(line));
            if (code != 0 && patchFailure != null)
                throw new Problem($"Patch failed. {patchFailure}. Open Details to copy the report.", failureCode);
            if (code != 0 || !File.Exists(report))
                throw new Problem(Advice(failureCode) ?? $"{last} failed. Open Details to copy the report.",
                                  failureCode ?? (code == 0 ? "MissingReceipt" : $"WorkerExit-{code}"));
            token.ThrowIfCancellationRequested();
            if (Paths.Overlap(Paths.Full(source.Folder), Paths.Full(target))) throw new Problem("Output folder changed.");
            using var receipt = JsonDocument.Parse(File.ReadAllBytes(report));
            var files = receipt.RootElement.GetProperty("files");
            if (files.GetRawText().Length < 100 || !files.TryGetProperty("terraria.vpk", out _) ||
                !files.TryGetProperty("INSTALL.txt", out _) || !files.TryGetProperty("terraria-native/steam-329/content/content.idx", out _) ||
                !files.TryGetProperty("terraria-native/steam-329/music/music.txt", out _)) throw new Problem("Incomplete build report.");
            int count = 0;
            foreach (var file in Paths.Files(stage, token))
            {
                var name = Path.GetRelativePath(stage,file).Replace('\\','/');
                if (!files.TryGetProperty(name,out var entry) || entry.GetProperty("sha256").GetString() != Paths.Hash(file))
                    throw new Problem("A file changed before copying. The output was not replaced.");
                count++;
            }
            if (count != files.EnumerateObject().Count()) throw new Problem("A file was removed before copying.");
            token.ThrowIfCancellationRequested();
            Commit(stage, target);
            ownStage=false;
            Update("Ready for VitaShell", 100);
        }
        catch (OperationCanceledException) { log.WriteLine("Cancelled"); throw; }
        catch (Exception e)
        {
            string reason = (e as Problem)?.Code ?? $"{e.GetType().Name}-{e.HResult:X8}";
            string step = operation.Length > 0 ? $"{phase}/{operation}" : phase;
            if (product.Length > 0) step += "/" + product;
            Summary = $"TVI {Version} | {step} {percentDone}% | {reason} | game {gameVersion} " +
                      $"{(verified ? "verified" : "unverified")} | Windows {Environment.OSVersion.Version.Build} | " +
                      $"{(int)watch.Elapsed.TotalSeconds}s | retries {retries}" + (memoryFailure ? " | OOM" : "") + trees;
            Memory();
            Trace($"Support: {Summary}");
            throw;
        }
        finally
        {
            if (ownStage) CleanupOwn(parent, stage);
            if (ownWork) CleanupOwn(cache, work);
        }
    }
}
