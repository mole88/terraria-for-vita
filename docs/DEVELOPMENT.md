# Host support library

The source tree builds a small C library for shared types, memory allocation and front and rear touch input.
To build the VPK, use the [Windows installer](https://github.com/mole88/terraria-for-vita/releases/tag/v0.4.1).

For GUI build instructions and third-party sources, see [installer components](COMPONENTS.md).

## Build and test on a host

Use CMake 3.20 or newer and a C17 compiler. The build downloads nothing and does
not need Terraria, Steam, GOG, a Vita SDK, or a connected device.

```sh
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build --config Release
ctest --test-dir build -C Release --output-on-failure
```

## README artwork

Run `python3 tools/readme_art.py` to regenerate the README icons, badges, Vita buttons and ground strips.
For a new release, change the version in `BADGES` first.
Add `--check` to list outdated files without changing them.

The project code is [MIT-licensed](../LICENSE).
Terraria belongs to Re-Logic. This project is not affiliated with or endorsed by
Re-Logic or Sony Interactive Entertainment.
