using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

internal sealed class Steam
{
    internal const string AppId = "105600", Depot = "105601", Manifest = "7870542231852314838";
    internal const string ConsoleCommand = "download_depot " + AppId + " " + Depot + " " + Manifest;
    internal static string Cache => Path.Combine(Paths.Cache,"Steam",AppId,Depot,Manifest);
    internal static string Earlier => Path.Combine(Paths.Profile,"Steam",AppId,Depot,Manifest); // of 0.4.2 and older
    internal const string Marker = "Use the Steam Mobile App to sign in with this QR code:";
    internal static string Expiry(bool approved) => approved ? "Steam download timed out. Retry to resume." : "This QR session expired. Try Download 1.4.6.2 again.";
    internal static string Failure(string line)
    {
        if (line.Contains("timed out",StringComparison.OrdinalIgnoreCase) || line.Contains("timeout",StringComparison.OrdinalIgnoreCase))
            return "Steam timed out. Check the connection, then try again.";
        if (line.Contains("not available from this account",StringComparison.OrdinalIgnoreCase) ||
            line.Contains("accessdenied",StringComparison.OrdinalIgnoreCase) || line.Contains("insufficient privileges",StringComparison.OrdinalIgnoreCase))
            return "This Steam account cannot access the Terraria depot. Check ownership or use a local 1.4.6.2 copy.";
        if ((line.Contains("manifest",StringComparison.OrdinalIgnoreCase) &&
            (line.Contains("404") || line.Contains("403") || line.Contains("Unable to download",StringComparison.OrdinalIgnoreCase))))
            return "Steam did not make this manifest available. Select a verified local copy instead.";
        return "";
    }

    // Only the pinned client's QR renderer writes this marker. It uses two equal block characters per cell.
    // The complete frame stays in memory just long enough to render it; never send lines to diagnostics.
    sealed class FrameReader(Action<Bitmap> display)
    {
        bool reading;
        int n, y;
        bool[,]? pixels;
        internal void Feed(string line)
        {
            if (line == Marker) { reading = true; n = y = 0; pixels = null; return; }
            if (!reading) return;
            if (n == 0)
            {
                n = line.Length / 2;
                if (n < 29 || n > 185 || n % 4 != 1) throw new Problem("The Steam QR frame was incomplete. Try again.");
                pixels = new bool[n,n];
            }
            if (line.Length != 2 * n) throw new Problem("The Steam QR frame changed. Try again.");
            for (int x = 0; x < n; x++)
            {
                char c = line[x * 2];
                if (c != line[x * 2 + 1] || (c != ' ' && c != '\u2588')) throw new Problem("Steam QR encoding is unavailable.");
                pixels![x,y] = c == '\u2588';
            }
            if (++y != n) return;
            reading = false;
            if (pixels![0,0] || !pixels[4,4] || !pixels[n - 5,4] || !pixels[4,n - 5])
                throw new Problem("Steam returned an unreadable QR code. Try again.");
            const int scale = 6;
            var bitmap = new Bitmap(n * scale,n * scale);
            using (var graph = Graphics.FromImage(bitmap))
            {
                graph.Clear(Color.White);
                for (int yy = 0; yy < n; yy++)
                for (int xx = 0; xx < n; xx++)
                    if (pixels[xx,yy]) graph.FillRectangle(Brushes.Black,xx * scale, yy * scale,scale,scale);
            }
            Array.Clear(pixels);
            pixels = null;
            display(bitmap);
        }
    }

    internal static async Task<string?> Fetch(Action<Bitmap?> qr, Action<Step> notify, CancellationToken token)
    {
        Paths.Check(Cache);
        Paths.RequireSpace((Paths.Cache, 2560));
        Paths.Writable(Paths.Cache);
        // Also prefer a complete depot already obtained by the official Steam client.
        foreach (string local in Source.Find())
        {
            Source cached;
            try { cached = Source.Inspect(local); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or Problem) { continue; }
            if (cached.Store == "Steam" && cached.Edition.Length != 0)
            {
                try
                {
                    cached.Verify(n=>notify(new("Checking the Steam copy",n,"Verifying the existing download.")),token);
                    return cached.Folder;
                }
                catch (Problem) { /* request manifest verification and repair from the official client */ }
            }
        }
        notify(new("Checking the Steam client",0,"DepotDownloader 3.4.0 · local sign-in only"));
        var kit = Paths.Runtime(token,progress: title=>notify(new(title,0,"First use only. Downloading from GitHub and PyPI.")));
        var client = Path.Combine(kit,"depot/DepotDownloader.dll");
        string[] args = 
            [client,"-app",AppId,"-depot", Depot,"-manifest",Manifest,"-qr","-validate","-dir",Cache];
        {
            Paths.Writable(Cache);
            foreach (var _ in Paths.Files(Cache,token)) { }
        }
        var command = Engine.Command(Path.Combine(kit,"dotnet/dotnet.exe"), Paths.Cache,kit,args);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
        limit.CancelAfter(TimeSpan.FromMinutes(3));
        int seen = 0;
        var frames = new FrameReader(b => {
            seen++; qr(b);
            notify(new("Confirm in Steam Mobile",0,
                seen == 1 ? "Scan with Steam Guard, then approve this sign-in." : "Code refreshed. Scan the current code."));
        });
        var reason = "";
        bool approved = false, downloaded = false, manifest = false;
        int code;
        try
        {
            code = await Engine.Child(command, line => {
                frames.Feed(line);
                if (line.Contains("licenses for account!",StringComparison.OrdinalIgnoreCase))
                {
                    approved = true;
                    qr(null);
                    limit.CancelAfter(TimeSpan.FromHours(1));
                    notify(new("Downloading Terraria 1.4.6.2", 1, "Your current Steam installation is unchanged."));
                }
                if (line.Contains("Manifest " + Manifest + " (",StringComparison.Ordinal)) manifest = true;
                if (line.Contains("Depot " + Depot + " - Downloaded ",StringComparison.Ordinal)) downloaded = true;
                string msg = Failure(line);
                if (msg.Length > 0) reason = msg;
                if (approved && Regex.Match(line, @"^\s*(\d{1,3})(?:\.\d+)?%") is { Success: true } match)
                    notify(new("Downloading Terraria 1.4.6.2",Math.Min(99,int.Parse(match.Groups[1].Value)), "Separate Steam cache"));
            },limit.Token);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new Problem(Expiry(approved));
        }
        finally { qr(null); }
        if (code != 0 || !approved || !manifest || !downloaded || !File.Exists(Path.Combine(Cache,"Terraria.exe")))
            throw new Problem(reason.Length > 0 ? reason : "Steam did not complete this manifest. Retry, or use the Steam console.");
        var copy = Source.Inspect(Cache);
        if (copy.Store != "Steam" || copy.Edition.Length == 0)
            throw new Problem("Steam download completed. This release has no matching trusted Steam fingerprint yet. Files were kept for verification.");
        copy.Verify(_ => {},token);
        return copy.Folder;
    }
}
