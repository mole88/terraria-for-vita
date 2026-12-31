using System.Runtime.InteropServices;

internal static class Program
{
    internal static string Friendly(Exception e) => e switch {
        OperationCanceledException => "Cancelled. Existing game files and previous builds have not been replaced.",
        Problem p => p.Message,
        UnauthorizedAccessException => "Access denied. Choose a writable local folder and try again.",
        FileNotFoundException => "A required file is missing. Check the game folder and re-extract the full installer archive.",
        IOException => "A file could not be read or written. Check free space, close open files and retry.",
        _ => "The build could not continue. Check Details and retry with a clean copy of the installer."
    };
    // Child programs inherit the mode. A missing library or a crash ends the child with a code. A system error box
    // of a windowless child would hold the build forever.
    [DllImport("kernel32.dll")]
    static extern uint SetErrorMode(uint mode);
    [STAThread]
    static int Main(string[] args)
    {
        SetErrorMode(0x8003); // FAILCRITICALERRORS, NOGPFAULTERRORBOX, NOOPENFILEERRORBOX
        ApplicationConfiguration.Initialize();
        bool normal = args.Length == 0 || args is ["--steam"];
        try
        {
            if (RuntimeInformation.OSArchitecture != Architecture.X64 || !OperatingSystem.IsWindowsVersionAtLeast(10,0,10240))
                throw new Problem("This installer needs Windows 10 or 11 (x64).");
            using var guard = new Mutex(true,@"Local\TerrariaVitaInstaller-105600",out var first);
            if (!first) throw new Problem("Another installer is already running. Switch to that window.");
            Paths.Full(Paths.App);
            if (!normal) return 64;
            using var window = new Window(args);
            Application.Run(window);
            return window.Result;
        }
        catch (Exception e)
        {
            if (normal) MessageBox.Show(Friendly(e),"Terraria for PS Vita",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return e is Problem ? 2 : 3;
        }
    }
}
