using System.Diagnostics;
using System.Drawing.Drawing2D;

internal sealed class Window : Form
{
    readonly Color ink = Color.FromArgb(32,38,43), grey = Color.FromArgb(77,83,91), accent = Color.FromArgb(13,93,80);
    readonly Label title = new(), about = new(), game = new(), edition = new(), output = new(), hint = new(), elapsed = new();
    readonly ComboBox source = new() { DropDownStyle=ComboBoxStyle.DropDown, IntegralHeight=true };
    readonly TextBox target = new();
    readonly Button pickGame = new(), pickOut = new(), primary = new(), stop = new();
    readonly ProgressBar bar = new() { Minimum=0, Maximum=100 };
    readonly LinkLabel details = new(), download = new(), console = new(), guide = new();
    readonly PictureBox picture = new() { BackColor=Color.White };
    readonly System.Windows.Forms.Timer clock = new() { Interval=1000 };
    readonly Stopwatch time = new();
    readonly string[] args;
    CancellationTokenSource? active;
    string? support, logName;
    bool close, done;
    internal int Result = 1;

    internal Window(string[] args)
    {
        this.args = args;
        Text = "Terraria for PS Vita";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI",10F);
        BackColor = Color.White;
        ForeColor = ink;
        ShowIcon = false;
        Controls.AddRange([title,about,game,source,pickGame,edition,output,target,pickOut,hint,details,
                           download,console,primary,elapsed,bar,picture,guide,stop]);
        foreach (var label in new[]{title,about,game,edition,output,hint,elapsed})
        {
            label.ForeColor = grey;
            label.AutoEllipsis = true;
        }
        foreach (var label in new[]{game,output,title}) { label.ForeColor=ink; label.Font=new Font(Font,FontStyle.Bold); }
        title.Font = new Font("Segoe UI",16,FontStyle.Bold);
        foreach (var link in new[]{details,download,console,guide})
        {
            link.LinkColor = accent;
            link.ActiveLinkColor = ink;
            link.LinkBehavior = LinkBehavior.HoverUnderline;
        }
        game.Text = "&Game source";
        output.Text = "&Output folder";
        pickGame.Text = "Browse…"; pickOut.Text = "Browse…";
        primary.BackColor = accent;
        primary.ForeColor = Color.White;
        primary.FlatStyle = FlatStyle.Flat; primary.FlatAppearance.BorderSize=0;
        primary.Font = new Font(Font,FontStyle.Bold);
        download.Text = "Download 1.4.6.2";
        console.Text = "Steam console";
        details.Text = "Details";
        guide.Text = "Installation guide";
        stop.Text = "Cancel";
        picture.Paint += (s,e) => {
            if (picture.Tag is not Bitmap bitmap) return;
            int units=bitmap.Width / 6;
            int width=Math.Max(1,Math.Min(picture.Width,picture.Height)/units)*units;
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(bitmap,(picture.Width-width)/2,(picture.Height-width)/2,width,width);
        };
        target.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Terraria 1.4.6.2 for Vita");
        pickGame.Click += (_,_) => Browse(true);
        pickOut.Click += (_,_) => Browse(false);
        source.SelectedIndexChanged += (_,_) => InspectSource();
        source.Validated += (_,_) => InspectSource();
        source.TextChanged += (_,_) => edition.Text="";
        stop.Click += (_,_) => Cancel();
        primary.Click += async (_,_) => { if (done) Open(target.Text); else await Run(false); };
        download.LinkClicked += async (_,_) => {
            if (MessageBox.Show(this,"Use your verified local copy if available, or request a separate download using DepotDownloader?\n\nFor the official Steam client, choose Cancel and select Steam console instead. Never approve a request flagged as suspicious.",
                "Download Terraria 1.4.6.2", MessageBoxButtons.OKCancel,MessageBoxIcon.Information)==DialogResult.OK)
                await Run(true);
        };
        details.LinkClicked += (_,_) => Details();
        guide.LinkClicked += (_,_) => Open(Path.Combine(target.Text,"INSTALL.txt"));
        console.LinkClicked += (_,_) => {
            string cmd = Steam.ConsoleCommand;
            if (MessageBox.Show(this, "Open the Steam console and copy this command to the clipboard?\n\n"+cmd+
                "\n\nPaste it in Steam, press Enter, wait for the complete download, then browse to the depot folder. Your installation will not be rolled back.",
                "Steam console",MessageBoxButtons.OKCancel,MessageBoxIcon.Information) != DialogResult.OK) return;
            try { Clipboard.SetText(cmd); Open("steam://open/console"); }
            catch { hint.Text="Clipboard unavailable. Enter the command manually in Steam."; }
        };
        clock.Tick += (_,_) => elapsed.Text = time.Elapsed.ToString(@"hh\:mm\:ss") + " elapsed";
        FormClosing += (_,e) => { if (active!=null) { e.Cancel=true; close=true; Cancel(); } };
        FormClosed += (_,_) => { clock.Dispose(); SetQr(null); };
        DpiChanged += (_,e) => BeginInvoke(()=>Arrange(e.DeviceDpiNew));
        Shown += async (_,_) => {
            Arrange(DeviceDpi);
            FormView();
            int verified=-1;
            foreach (var path in Source.Find())
            {
                int index=source.Items.Add(path);
                try { if (verified<0 && Source.Inspect(path).Edition.Length>0) verified=index; }
                catch (Exception e) when (e is Problem or UnauthorizedAccessException or IOException) { }
            }
            if (source.Items.Count>0) source.SelectedIndex=Math.Max(0,verified);
            InspectSource();
            if (args is ["--steam"]) await Run(true);
        };
        Arrange(DeviceDpi);
    }

    void Arrange(int dpi)
    {
        int D(int n) => (int)Math.Round(n*dpi/96d);
        void Place(Control c,int x,int y,int w,int h) => c.SetBounds(D(x),D(y),D(w),D(h));
        SuspendLayout();
        ClientSize = new Size(D(562),D(410));
        Place(title,26,20,510,36); Place(about,27,64,508,51);
        Place(game,27,122,210,23); Place(edition,213,122,323,23);
        edition.TextAlign=ContentAlignment.TopRight;
        Place(source,27,147,411,29); Place(pickGame,447,145,89,31);
        Place(output,27,191,400,24); Place(target,27,218,411,28); Place(pickOut,447,215,89,31);
        Place(hint,27,260,508,61); Place(download,27,319,140,24); Place(console,185,319,140,24);
        Place(details,27,360,114,27); Place(primary,345,351,191,40); Place(guide,152,360,182,27);
        Place(bar,27,121,509,10); Place(picture,174,136,214,214);
        Place(elapsed,182,361,186,25); Place(stop,410,352,126,37);
        ResumeLayout(true);
    }

    void FormView(string? message = null)
    {
        foreach (Control c in Controls) c.Visible=false;
        title.Text="Build Terraria for PS Vita";
        about.Text="Use your own Steam copy of Terraria 1.4.6.2 or select Download 1.4.6.2 below. First use needs internet for build tools from GitHub and PyPI.";
        foreach (var c in new Control[]{title,about,game,source,pickGame,edition,output,target,pickOut,hint,details,download,console,primary}) c.Visible=true;
        hint.Text=message ?? "Allow 5 GB for temporary files and 4 GB for output. Steam downloads a separate copy to %LOCALAPPDATA%\\TVI\\Steam (up to 2.5 GB extra).";
        primary.Text="Build for PS Vita";
        AcceptButton=primary; CancelButton=null;
    }
    void InspectSource()
    {
        try { var info=Source.Inspect(source.Text); edition.Text=info.Description+(info.Edition=="" ? " · unsupported" : ""); }
        catch { edition.Text="Select a Terraria folder"; }
    }
    void Browse(bool selectGame)
    {
        using var picker = new FolderBrowserDialog { Description = selectGame ? "Select your Terraria game folder" : "Choose the output folder",
            UseDescriptionForTitle=true,ShowNewFolderButton=!selectGame };
        if (picker.ShowDialog(this)!=DialogResult.OK) return;
        if (selectGame) { source.Text=picker.SelectedPath; InspectSource(); }
        else target.Text=picker.SelectedPath;
    }
    void Open(string path)
    {
        try { Process.Start(new ProcessStartInfo(path){UseShellExecute=true}); }
        catch { MessageBox.Show(this,"Windows could not open this location.",Text); }
    }
    void Details()
    {
        if (support != null)
        {
            var choice = MessageBox.Show(this,
                $"{support}\n\nCopy this summary to share with support?\n\n" +
                $"Yes copies the text above. No opens the folder containing {logName}.",
                "Build failed", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
            if (choice == DialogResult.Yes)
            {
                try { Clipboard.SetText(support); hint.Text="Report copied. Paste it into your issue or comment."; }
                catch { hint.Text="Clipboard unavailable. Open Details and choose No for the log."; }
            }
            else if (choice == DialogResult.No) Open(Paths.Reports);
            return;
        }
        var answer=MessageBox.Show(this,
            "The installer never edits your Steam installation. It verifies checksums, reconstructs the port locally and checks the finished package.\n\n"+
            "Steam uses a separate copy in:\n"+Steam.Cache+"\n\nLogs include input checks, build steps, retries and error codes. Open the diagnostics folder?",
            "Build details",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
        if (answer==DialogResult.Yes) { try { Paths.Writable(Paths.Reports); Open(Paths.Reports); } catch { hint.Text="Cannot open the diagnostics folder."; } }
    }
    void SetQr(Bitmap? bitmap)
    {
        (picture.Tag as Bitmap)?.Dispose(); picture.Tag=bitmap;
        picture.Visible=bitmap!=null; picture.Invalidate();
    }
    void Cancel()
    {
        if (active==null) return;
        stop.Enabled=false; title.Text="Cancelling…";
        SetQr(null); _=active.CancelAsync();
    }
    void StepView(Step step)
    {
        if (active==null || active.IsCancellationRequested) return;
        title.Text=step.Title;
        bar.Value=Math.Clamp(step.Percent,0,100);
        about.Text=step.Detail;
    }
    async Task Run(bool steam)
    {
        if (active!=null) return;
        string folder=source.Text, destination=target.Text;
        support = logName = null;
        Engine? build = null;
        active = new CancellationTokenSource();
        var token=active.Token;
        foreach (Control c in Controls) c.Visible=false;
        foreach (var c in new Control[]{title,about,bar,elapsed,details,stop}) c.Visible=true;
        stop.Enabled=true; CancelButton=stop; AcceptButton=null;
        elapsed.Text="00:00:00 elapsed"; time.Restart(); clock.Start();
        StepView(new(steam ? "Preparing Steam" : "Checking game files",0,"Your original files stay untouched."));
        try
        {
            IProgress<Step> messages = new Progress<Step>(StepView);
            IProgress<Bitmap?> qr = new Progress<Bitmap?>(b=>{if(active!=null && !token.IsCancellationRequested) SetQr(b); else b?.Dispose();});
            await Task.Run(async () => {
                if (steam)
                {
                    string? selected=await Steam.Fetch(qr.Report,messages.Report,token);
                    folder=selected ?? throw new Problem("No validated Steam files were found.");
                }
                build = new Engine(messages.Report,token);
                await build.Build(folder,destination);
            },token);
            Result=0;
            done=true;
            foreach (Control c in Controls) c.Visible=false;
            foreach (var c in new Control[]{title,about,details,guide,primary,hint}) c.Visible=true;
            title.Text="Ready for VitaShell";
            about.Text="Your VPK and game data passed verification. Open INSTALL.txt before copying them to your PS Vita.";
            hint.Text=destination;
            primary.Text="Open folder"; AcceptButton=primary; CancelButton=null;
        }
        catch (Exception e)
        {
            Result=e is OperationCanceledException ? 6 : 2;
            support = build?.Summary;
            logName = build?.LogName;
            FormView(Program.Friendly(e));
            if (support != null) about.Text = "Build failed. Click Details to copy a short report or open the log.";
        }
        finally
        {
            time.Stop(); clock.Stop(); SetQr(null); active.Dispose(); active=null;
            if (close) BeginInvoke(Close);
        }
    }
}
