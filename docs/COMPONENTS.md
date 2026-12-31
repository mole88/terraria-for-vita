# Windows installer 0.5 components

The [installer](https://github.com/mole88/terraria-for-vita/releases/tag/v0.5.1) includes a Windows GUI, a local build kit and supporting tools. It builds Terraria 1.4.6.2 for PS Vita. The installer is unsigned.

## Source and notices

- **Windows GUI** - The source is in [installer](../installer/BUILD.md) and in `installer-src.zip`. Follow `BUILD.md`. Use .NET SDK 10.0.401 on Windows x64.
- **Build scripts** - `source.zip` contains the Python build scripts and the Vita-specific edits. The build obtains game inputs locally. Keep your inputs, VPK, game data and saves private.
- **Steam download** - [DepotDownloader 3.4.0](https://github.com/SteamRE/DepotDownloader/tree/DepotDownloader_3.4.0) is a separate GPL-2.0 program. Its modified source is in `native.zip/depot/ClientSource.zip` alongside the license. The changes select the supported manifest, use .NET 10 and keep account settings in memory. See `THIRD-PARTY.txt` for the build command. You can also use the official Steam client.
- **SteamKit2 3.2.0** - The unmodified LGPL-2.1-only library is a separate DLL. Download the [corresponding source](https://github.com/mole88/terraria-for-vita/releases/download/v0.5.1/SteamKit2-3.2.0-source.zip) from this release or [upstream](https://github.com/SteamRE/SteamKit/tree/c31ce16a766c35a0a3a94a6802f13e9bbd2a1281). With .NET 8, build `SteamKit2/SteamKit2/SteamKit2.csproj` in Release mode. For a modified client, build DepotDownloader against your library, then run that client separately. The installer validates its managed cache.
- **Notices** - `licenses.zip` contains dependency licenses, upstream notices and the additional source inventory. The original component licenses govern each dependency. The project MIT license does not cover Terraria or third-party components.

## What ships in the installer

| Component | Version | Terms and location |
| --- | --- | --- |
| .NET runtime and Windows Desktop | 8.0.27 and 10.0.12 runtimes, Desktop 10.0.12 | See the Microsoft distribution terms and notices under `native.zip/dotnet/` and the runtime package notices under `licenses.zip/additional/` |
| [Python](https://www.python.org/downloads/release/python-31210/) | 3.12.10 | Python license in `native.zip/python/LICENSE.txt` and bundled library notices in `licenses.zip` |
| [OpenSSL](https://github.com/openssl/openssl/tree/openssl-3.0.16) | 3.0.16 | Apache-2.0 |
| [ILSpy](https://github.com/icsharpcode/ILSpy/tree/v9.1) | 9.1.0.7988 | MIT |
| [FNA](https://github.com/FNA-XNA/FNA/tree/6f9735ad5b495b36581b1387824fa57f371937a2) | 6f9735ad | Ms-PL and accompanying notices under `native.zip/fna-licenses/` |
| [SDL2](https://github.com/libsdl-org/SDL/tree/release-2.32.10) | 2.32.10 | Zlib |
| [python-lz4](https://github.com/python-lz4/python-lz4) | 4.4.5 | BSD-3-Clause, with the LZ4 library under BSD-2-Clause. Notices in `native.zip/python/Lib/site-packages/lz4-4.4.5.dist-info/` |
| [CMake](https://cmake.org/) | 3.31.6 | BSD-3-Clause and upstream notices in `licenses.zip/additional/cmake/` |
| [Ninja](https://ninja-build.org/) | 1.11.1.4 wheel | Apache-2.0 |

## First-use downloads

The installer obtains [VitaSDK](https://github.com/vitasdk/autobuilds/releases/tag/sdk-snapshot-20260825.611.1) and the [support packages](https://github.com/vitasdk/vitasdk-autobuild/releases/tag/packages-2026.08-snapshot-20261024.61.1) directly from their upstream releases. These include the Vita cross-compiler, zlib, bzip2, libjpeg-turbo, libpng, FreeType and libvita2d. [NumPy 2.2.6](https://pypi.org/project/numpy/2.2.6/) comes from PyPI. The pinned package list is in `native.zip/packages.json`. The extracted tools stay on the PC.

## Managed package inventory

The following packages supply runtime files to the build tools or Steam client. Versions come from the packaged dependency manifests. Follow each link for upstream package metadata.

| NuGet package | Version | License |
| --- | --- | --- |
| [K4os.Compression.LZ4](https://www.nuget.org/packages/K4os.Compression.LZ4/1.3.8) | 1.3.8 | MIT |
| [McMaster.Extensions.CommandLineUtils](https://www.nuget.org/packages/McMaster.Extensions.CommandLineUtils/4.1.1) | 4.1.1 | Apache-2.0 |
| [McMaster.Extensions.Hosting.CommandLine](https://www.nuget.org/packages/McMaster.Extensions.Hosting.CommandLine/4.1.1) | 4.1.1 | Apache-2.0 |
| [Microsoft.CodeAnalysis.CSharp](https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp/4.14.0) | 4.14.0 | MIT |
| [Microsoft.CodeAnalysis.Common](https://www.nuget.org/packages/Microsoft.CodeAnalysis.Common/4.14.0) | 4.14.0 | MIT |
| [Microsoft.Extensions.Configuration.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Abstractions/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.Configuration.Binder](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Binder/8.0.2) | 8.0.2 | MIT |
| [Microsoft.Extensions.Configuration.CommandLine](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.CommandLine/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.Configuration.EnvironmentVariables](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.EnvironmentVariables/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.Configuration.FileExtensions](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.FileExtensions/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Configuration.Json](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Json/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Configuration.UserSecrets](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.UserSecrets/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Configuration](https://www.nuget.org/packages/Microsoft.Extensions.Configuration/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.DependencyInjection.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/8.0.2) | 8.0.2 | MIT |
| [Microsoft.Extensions.DependencyInjection](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Diagnostics.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics.Abstractions/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Diagnostics](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.FileProviders.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Abstractions/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.FileProviders.Physical](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Physical/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.FileSystemGlobbing](https://www.nuget.org/packages/Microsoft.Extensions.FileSystemGlobbing/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.Hosting.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.Hosting.Abstractions/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Hosting](https://www.nuget.org/packages/Microsoft.Extensions.Hosting/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Abstractions/8.0.2) | 8.0.2 | MIT |
| [Microsoft.Extensions.Logging.Configuration](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Configuration/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging.Console](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Console/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging.Debug](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Debug/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging.EventLog](https://www.nuget.org/packages/Microsoft.Extensions.Logging.EventLog/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging.EventSource](https://www.nuget.org/packages/Microsoft.Extensions.Logging.EventSource/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Logging](https://www.nuget.org/packages/Microsoft.Extensions.Logging/8.0.1) | 8.0.1 | MIT |
| [Microsoft.Extensions.Options.ConfigurationExtensions](https://www.nuget.org/packages/Microsoft.Extensions.Options.ConfigurationExtensions/8.0.0) | 8.0.0 | MIT |
| [Microsoft.Extensions.Options](https://www.nuget.org/packages/Microsoft.Extensions.Options/8.0.2) | 8.0.2 | MIT |
| [Microsoft.Extensions.Primitives](https://www.nuget.org/packages/Microsoft.Extensions.Primitives/8.0.0) | 8.0.0 | MIT |
| [Mono.Cecil](https://www.nuget.org/packages/Mono.Cecil/0.11.6) | 0.11.6 | MIT |
| [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json/13.0.3) | 13.0.3 | MIT |
| [NuGet.Common](https://www.nuget.org/packages/NuGet.Common/6.13.2) | 6.13.2 | Apache-2.0 |
| [NuGet.Configuration](https://www.nuget.org/packages/NuGet.Configuration/6.13.2) | 6.13.2 | Apache-2.0 |
| [NuGet.Frameworks](https://www.nuget.org/packages/NuGet.Frameworks/6.13.2) | 6.13.2 | Apache-2.0 |
| [NuGet.Packaging](https://www.nuget.org/packages/NuGet.Packaging/6.13.2) | 6.13.2 | Apache-2.0 |
| [NuGet.Protocol](https://www.nuget.org/packages/NuGet.Protocol/6.13.2) | 6.13.2 | Apache-2.0 |
| [NuGet.Versioning](https://www.nuget.org/packages/NuGet.Versioning/6.13.2) | 6.13.2 | Apache-2.0 |
| [QRCoder](https://www.nuget.org/packages/QRCoder/1.6.0) | 1.6.0 | MIT |
| [SteamKit2](https://www.nuget.org/packages/SteamKit2/3.2.0) | 3.2.0 | LGPL-2.1-only |
| [System.Collections.Immutable](https://www.nuget.org/packages/System.Collections.Immutable/9.0.4) | 9.0.4 | MIT |
| [System.Composition.AttributedModel](https://www.nuget.org/packages/System.Composition.AttributedModel/9.0.4) | 9.0.4 | MIT |
| [System.Diagnostics.EventLog](https://www.nuget.org/packages/System.Diagnostics.EventLog/8.0.1) | 8.0.1 | MIT |
| [System.IO.Hashing](https://www.nuget.org/packages/System.IO.Hashing/9.0.4) | 9.0.4 | MIT |
| [System.IO.Packaging](https://www.nuget.org/packages/System.IO.Packaging/10.0.0) | 10.0.0 | MIT |
| [System.Reflection.Metadata](https://www.nuget.org/packages/System.Reflection.Metadata/9.0.4) | 9.0.4 | MIT |
| [System.Security.Cryptography.Pkcs](https://www.nuget.org/packages/System.Security.Cryptography.Pkcs/6.0.4) | 6.0.4 | MIT |
| [System.Security.Cryptography.ProtectedData](https://www.nuget.org/packages/System.Security.Cryptography.ProtectedData/4.4.0) | 4.4.0 | MIT |
| [System.Security.Permissions](https://www.nuget.org/packages/System.Security.Permissions/10.0.0) | 10.0.0 | MIT |
| [System.Windows.Extensions](https://www.nuget.org/packages/System.Windows.Extensions/10.0.0) | 10.0.0 | MIT |
| [ZstdSharp.Port](https://www.nuget.org/packages/ZstdSharp.Port/0.8.5) | 0.8.5 | MIT |
| [protobuf-net.Core](https://www.nuget.org/packages/protobuf-net.Core/3.2.52) | 3.2.52 | Apache-2.0 |
| [protobuf-net](https://www.nuget.org/packages/protobuf-net/3.2.52) | 3.2.52 | Apache-2.0 |
