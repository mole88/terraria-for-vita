<h1 align="center">
  <img src="docs/readme/title.svg" alt="TerrariaVita" height="60" align="top"><br>
  <img src="docs/readme/hero.png" alt="PS Vita showing a snowy forest in Terraria" width="640" align="top">
</h1>
<p align="center">
  An unofficial native port of Terraria 1.4.6.2 for PlayStation Vita
</p>
<p align="center">
  <a href="https://github.com/mole88/terraria-for-vita/releases/download/v0.5.1/TerrariaVitaInstaller-win-x64.zip"><img src="docs/readme/badges/download.svg" alt="Download the Windows installer v0.5.1"></a>
  <a href="https://store.steampowered.com/app/105600/Terraria/"><img src="docs/readme/badges/terraria.svg" alt="Terraria 1.4.6.2"></a>
  <a href="#status"><img src="docs/readme/badges/platform.svg" alt="Platform: PS Vita"></a>
  <a href="LICENSE"><img src="docs/readme/badges/license.svg" alt="License: MIT"></a>
</p>
<p align="center">
  <a href="#installation">Installation</a> &middot;
  <a href="#controls">Controls</a> &middot;
  <a href="#screenshots">Screenshots</a> &middot;
  <a href="#status">Status</a> &middot;
  <a href="#known-issues">Known issues</a>
</p>
<p align="center"><img src="docs/readme/surface.svg" alt="" width="880"></p>

> [!IMPORTANT]
> You need your own Windows copy of **Terraria 1.4.6.2** from [Steam](https://store.steampowered.com/app/105600/Terraria/). GOG copies and other versions are unsupported.

## <img src="docs/readme/icons/installation.svg" alt="" width="28" align="absmiddle">&nbsp;Installation

You need a Windows 10/11 x64 PC with 10 GB free and a homebrew-enabled Vita with [VitaShell](https://github.com/TheOfficialFloW/VitaShell/releases) and 2 GB free.
The [full guide](docs/INSTALLATION.md) covers every step in detail.

1. **Build.** Extract the entire [installer ZIP](https://github.com/mole88/terraria-for-vita/releases/download/v0.5.1/TerrariaVitaInstaller-win-x64.zip) and run `TerrariaVitaInstaller.exe`. Select your game folder and an empty output folder, then click **Build for PS Vita**. This takes about an hour.
2. **Copy.** Transfer the `terraria-native` folder to `ux0:data/` with VitaShell.
3. **Install.** Transfer `terraria.vpk`, open it in VitaShell and start the game from LiveArea.

- **Steam has a newer version?** [Get 1.4.6.2](docs/INSTALLATION.md#get-terraria-1462-from-steam) first.
- **Already have the port?** Back up your saves and follow the [update steps](docs/INSTALLATION.md#update-the-port).

## <img src="docs/readme/icons/controls.svg" alt="" width="28" align="absmiddle">&nbsp;Controls

<table>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/left-stick.svg" alt="Left stick" align="absmiddle"></td><td>Move</td>
    <td align="center" width="72"><img src="docs/readme/buttons/right-stick.svg" alt="Right stick" align="absmiddle"></td><td>Aim</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/l.svg" alt="L" align="absmiddle"></td><td>Grapple</td>
    <td align="center" width="72"><img src="docs/readme/buttons/r.svg" alt="R" align="absmiddle"></td><td>Use item</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/dpad-left-right.svg" alt="D-pad left and right" align="absmiddle"></td><td>Hotbar</td>
    <td align="center" width="72"><img src="docs/readme/buttons/triangle.svg" alt="Triangle" align="absmiddle"></td><td>Inventory</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/dpad-up-down.svg" alt="D-pad up and down" align="absmiddle"></td><td>Quick heal / buff</td>
    <td align="center" width="72"><img src="docs/readme/buttons/circle.svg" alt="Circle" align="absmiddle"></td><td>Interact</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/start.svg" alt="START" align="absmiddle"></td><td>Map</td>
    <td align="center" width="72"><img src="docs/readme/buttons/cross.svg" alt="Cross" align="absmiddle"></td><td>Jump</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/select.svg" alt="SELECT" align="absmiddle"></td><td>Mount</td>
    <td align="center" width="72"><img src="docs/readme/buttons/square.svg" alt="Square" align="absmiddle"></td><td>Smart cursor on / off</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/rear-top-left.svg" alt="Rear touch panel, top left" align="absmiddle"></td><td>Smart select (hold)</td>
    <td align="center" width="72"><img src="docs/readme/buttons/rear-top-right.svg" alt="Rear touch panel, top right" align="absmiddle"></td><td>Lock on to an enemy</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/rear-bottom-left.svg" alt="Rear touch panel, bottom left" align="absmiddle"></td><td>Quick mana</td>
    <td align="center" width="72"><img src="docs/readme/buttons/rear-bottom-right.svg" alt="Rear touch panel, bottom right" align="absmiddle"></td><td>Next loadout</td>
  </tr>
</table>

<img src="docs/readme/buttons/start.svg" alt="START" align="absmiddle"> + <img src="docs/readme/buttons/select.svg" alt="SELECT" align="absmiddle"> saves and exits. <img src="docs/readme/buttons/select.svg" alt="SELECT" align="absmiddle"> + <img src="docs/readme/buttons/l.svg" alt="L" align="absmiddle"> / <img src="docs/readme/buttons/r.svg" alt="R" align="absmiddle"> zooms the camera.
On the map, <img src="docs/readme/buttons/l.svg" alt="L" align="absmiddle"> / <img src="docs/readme/buttons/r.svg" alt="R" align="absmiddle"> or the top of the rear touch panel zooms.

With the inventory open:

<table>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/cross.svg" alt="Cross" align="absmiddle"></td><td>Pick up / place</td>
    <td align="center" width="72"><img src="docs/readme/buttons/l.svg" alt="L" align="absmiddle"></td><td>Take one, use or open</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/square.svg" alt="Square" align="absmiddle"></td><td>Equip</td>
    <td align="center" width="72"><img src="docs/readme/buttons/r.svg" alt="R" align="absmiddle"></td><td>Favorite, move to chest or sell</td>
  </tr>
  <tr>
    <td align="center" width="92"><img src="docs/readme/buttons/select.svg" alt="SELECT" align="absmiddle"></td><td>Trash</td>
    <td align="center" width="72"><img src="docs/readme/buttons/start.svg" alt="START" align="absmiddle"></td><td>Settings</td>
  </tr>
</table>

The front touchscreen also works. There are four more presets and full rebinding in **Settings &#8594; Controls**.

## <img src="docs/readme/icons/screenshots.svg" alt="" width="28" align="absmiddle">&nbsp;Screenshots

<p align="center">
  <img src="docs/media/screenshots/forest-grotto.png" alt="Pine forest with a flower grotto" width="49%">
  <img src="docs/media/screenshots/jungle-pond.png" alt="Jungle canopy beside a pond" width="49%">
</p>
<p align="center">
  <img src="docs/media/screenshots/cave.png" alt="Torch-lit cave with water and enemies" width="32.5%">
  <img src="docs/media/screenshots/ocean.png" alt="Ocean beach with palms and sea stacks" width="32.5%">
  <img src="docs/media/screenshots/inventory.png" alt="Inventory, equipment and crafting" width="32.5%">
</p>
<p align="center"><sub>Captured on a PS Vita at its native 960&#215;544.</sub></p>

## <img src="docs/readme/icons/status.svg" alt="" width="28" align="absmiddle">&nbsp;Status

| Feature | Support |
| --- | --- |
| Single player | Pre-Hardmode, Hardmode, bosses, events and Journey Mode |
| World generation | Small, Medium and Large worlds, all nine special seeds and 34 secret seed phrases |
| Languages | All twelve languages of the PC game. Some Vita-specific labels stay in English. |
| Multiplayer | Experimental. Join a 1.4.6.2 game on your local network or by IP address. Hold L and press SELECT to chat. |
| Hosting on Vita | Experimental. Up to seven guests can join. |
| Mods | Unsupported |

## <img src="docs/readme/icons/known-issues.svg" alt="" width="28" align="absmiddle">&nbsp;Known issues

- Boss fights can pause for a few seconds at the start. Frame rates may drop below 30 FPS during intense fights.
- Music may briefly cut out at nightfall.
- Textures may turn black when you join a server. If this happens, close the game completely and start it again.
- Creating a Small world takes about a minute on the Vita.
- The game supports 34 of the 38 secret seed phrases. If a phrase is unsupported, the game displays a message and skips world creation.

## <img src="docs/readme/icons/files.svg" alt="" width="28" align="absmiddle">&nbsp;Files on the Vita

```text
ux0:data/terraria-native/
|-- steam-329/            # everything that belongs to 1.4.6.2
|   |-- content/          # graphics and sounds, built from your copy
|   |-- music/            # music, built from your copy
|   |-- players/          # character saves
|   |-- worlds/           # world saves
|   `-- game.log          # check this log if the game fails to start
`-- players/, worlds/     # 1.4.5.8 saves, read but never changed
```

## <img src="docs/readme/icons/how-it-works.svg" alt="" width="28" align="absmiddle">&nbsp;How it works

The installer checks `Terraria.exe` and `Content`, translates the game code into C, applies the Vita changes and compiles it with VitaSDK.
It packages graphics, sound and music from your copy separately. This is why installing the VPK alone leaves the game without its data.

The repository contains the [installer source](installer/BUILD.md) and a small [support library](docs/DEVELOPMENT.md) with its tests. The build scripts ship inside the [release](https://github.com/mole88/terraria-for-vita/releases/tag/v0.5.1).

## <img src="docs/readme/icons/credits.svg" alt="" width="28" align="absmiddle">&nbsp;Credits

- **Terraria** by [Re-Logic](https://terraria.org/).
- [VitaSDK](https://vitasdk.org/), [vita2d](https://github.com/xerpi/libvita2d), [FNA](https://github.com/FNA-XNA/FNA),
  [ILSpy](https://github.com/icsharpcode/ILSpy), [Roslyn](https://github.com/dotnet/roslyn).
- The header uses the [PS Vita photo](https://commons.wikimedia.org/wiki/File:PlayStation-Vita-1101-FL.png) by Evan-Amos (public domain)
  and [Patrick Hand](https://fonts.google.com/specimen/Patrick+Hand) by Patrick Wagesreiter (OFL).
  The pixel icons, badges, Vita buttons and ground strips were drawn for this project.
- Claude, Codex and Gemini helped write the code under the maintainer's direction.

## <img src="docs/readme/icons/license.svg" alt="" width="28" align="absmiddle">&nbsp;License

The project code uses the [MIT license](LICENSE). See [installer components and sources](docs/COMPONENTS.md) for third-party terms.
Terraria and the artwork in the screenshots belong to Re-Logic. PlayStation and PS Vita are trademarks of Sony Interactive Entertainment.
This fan project is independent of Re-Logic and Sony Interactive Entertainment.

<p align="center"><img src="docs/readme/underground.svg" alt="" width="880"></p>
