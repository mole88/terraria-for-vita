# Windows installer source

This folder contains the Windows program from the [installer release](https://github.com/mole88/terraria-for-vita/releases/tag/v0.4.1).
It checks your copy of Terraria, downloads 1.4.6.2 from Steam if you ask it to, runs the build and verifies the result.

| File | Purpose |
| --- | --- |
| `Window.cs`, `Program.cs` | Window, messages and startup checks |
| `Source.cs`, `inputs.json` | Finds the game and verifies it by SHA-256 |
| `Steam.cs` | Downloads 1.4.6.2 with DepotDownloader and shows the QR code |
| `Engine.cs` | Runs the build, writes the log and checks the finished files |
| `Paths.cs`, `Pin.cs` | Safe file handling, bundled tools and their pinned hashes |

## Build

Use the .NET 10.0.401 SDK on Windows x64. From this folder, run

```sh
dotnet publish Installer.csproj -c Release -r win-x64 --self-contained true -o ../out
```

Copy the EXE into an extracted release, beside `native.zip` and `source.zip`. It needs these files to build the game.
`Pin.cs` binds the program to the exact files of that release.

The Python build scripts are in `source.zip` and `native.zip` inside the release. See [installer components](../docs/COMPONENTS.md) for third-party sources.
