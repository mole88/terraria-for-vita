<h1 align="center"><img src="docs/readme/title.svg" alt="TerrariaVita" height="96"></h1>
<p align="center">
  An unofficial native port of Terraria 1.4.6.2 for PlayStation Vita
</p>
<p align="center">
  <img src="docs/readme/hero.png" alt="PS Vita showing a snowy forest in Terraria" width="640">
</p>
<p align="center">
  <a href="https://github.com/mole88/terraria-for-vita/releases/download/v0.4.1/TerrariaVitaInstaller-win-x64.zip"><strong>Download the Windows x64 installer (v0.4.1)</strong></a>
  &nbsp;&middot;&nbsp; <a href="https://github.com/mole88/terraria-for-vita/releases/tag/v0.4.1">Installation guide</a>
</p>
<p align="center">
  <a href="#installation">Installation</a> &nbsp;&middot;&nbsp; <a href="#controls">Controls</a> &nbsp;&middot;&nbsp;
  <a href="#screenshots">Screenshots</a> &nbsp;&middot;&nbsp; <a href="#status">Status</a> &nbsp;&middot;&nbsp;
  <a href="#known-issues">Known issues</a>
</p>
<p align="center"><img src="docs/readme/surface.svg" alt="" width="880"></p>

> [!IMPORTANT]
> You need your own Windows copy of **Terraria 1.4.6.2** from [Steam](https://store.steampowered.com/app/105600/Terraria/).
> The installer builds **both the VPK and the game data** on your PC.
> Updating from 0.3? Back up `players/` and `worlds/` under `ux0:data/terraria-native/steam-329/` before updating the same app.
> GOG copies and Terraria 1.4.5.8 are unsupported.

## <img src="docs/readme/icons/installation.svg" alt="" width="28" align="absmiddle">&nbsp;Installation

You need Windows 10/11 x64 and a homebrew-enabled Vita with [VitaShell](https://github.com/TheOfficialFloW/VitaShell/releases).
Allow 5 GB on the system drive, 4 GB for output, up to 2.5 GB extra for Steam and at least 3.5 GB on `ux0:`.
The build takes about an hour. The first build needs internet to download tools from GitHub and PyPI.

1. Download [TerrariaVitaInstaller-win-x64.zip](https://github.com/mole88/terraria-for-vita/releases/download/v0.4.1/TerrariaVitaInstaller-win-x64.zip) (154 MiB).
   Extract the entire ZIP to a local NTFS folder. The installer is unsigned. Keep the inner archives intact and run `TerrariaVitaInstaller.exe` without administrator rights.
2. Set **Output folder** to an empty folder outside the game and installer folders.
3. Choose **one** of the following options.

| Your copy | What to do |
| --- | --- |
| Steam 1.4.6.2 already installed | Under **Game source**, select the folder containing `Terraria.exe` and `Content`. Click **Build for PS Vita**. Once the tools are cached, this works offline. |
| Steam, automatic | Click **Download 1.4.6.2** and confirm. If asked, scan the QR code in [Steam Mobile](https://store.steampowered.com/mobile). The installer finds or downloads the required version and starts the build. |
| Steam, official client | Follow the Steam console steps below. This also works if you prefer to sign in only through Steam. |

<details>
<summary><strong>Steam console instructions</strong> &middot; Use these if Steam has already updated the game past 1.4.6.2 or Steam Guard flags the QR sign-in.</summary>

Decline any unexpected or suspicious sign-in. In the Steam desktop client, sign in with the account that owns Terraria.
Click **Steam console** and **OK** in the installer. Paste the copied command into Steam and press Enter.

```text
download_depot 105600 105601 7870542231852314838
```

Wait for the download to finish. Under **Game source**, select the folder shown by Steam, usually
`steamapps\content\app_105600\depot_105601`. Click **Build for PS Vita**.
Keep the EXE and Content from the same unmodified copy. The installer rejects every other version.

</details>

### Transfer to your Vita

When the installer says **Ready for VitaShell**, click **Open folder**. Connect the Vita via USB or FTP in VitaShell.

1. For a first installation, copy the whole `terraria-native` folder into `ux0:data/`. For an update, keep your saves and replace only `content/` and `music/` under `steam-329/`. If your v0.3 game data is unchanged, skip this step and install the new VPK.
   Check for `ux0:data/terraria-native/steam-329/content/` and `ux0:data/terraria-native/steam-329/music/`.
2. Copy `terraria.vpk` to the Vita, open it in VitaShell and confirm installation.
3. Start **Terraria 1.4.6.2** from LiveArea.

**Already playing 1.4.5.8?** Back up `players/` and `worlds/` first. The new version is a separate app with its own data.
Your characters and worlds appear in its lists. It saves its own copies and leaves the 1.4.5.8 files unchanged. The new copies cannot go back.

## <img src="docs/readme/icons/controls.svg" alt="" width="28" align="absmiddle">&nbsp;Controls

| Button | Action | Button | Action |
| --- | --- | --- | --- |
| Left stick | Move | &#10005; | Jump |
| Right stick | Aim | R / L | Use item / Grapple |
| &#9675; | Interact | &#9633; (hold) | Smart cursor |
| &#9651; | Inventory | D-pad | Hotbar, quick heal and buff |
| START | Map (Settings with the inventory open) | START + SELECT | Save and exit |

The touchscreen and rear touch pad also work. There are four more presets and full rebinding in **Settings &#8594; Controls**.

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
| World generation | Small, Medium and Large worlds, all nine special seeds and 16 secret seed phrases |
| Languages | English and Russian |
| Multiplayer | Experimental. Use **Join via IP** to connect to a 1.4.6.2 server. Chat is unavailable. |
| Hosting on Vita and mods | Unsupported |

## <img src="docs/readme/icons/known-issues.svg" alt="" width="28" align="absmiddle">&nbsp;Known issues

- Boss fights can pause for a few seconds at the start. Frame rates may drop below 30 FPS during intense fights.
- Music may briefly cut out at nightfall.
- Creating a Small world takes about a minute on the Vita.
- The game supports 16 of the 38 secret seed phrases. If a phrase is unsupported, the game displays a message and skips world creation.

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

The [source tree](docs/DEVELOPMENT.md) contains the host support library and its tests. For the Windows builder, use [Releases](https://github.com/mole88/terraria-for-vita/releases/tag/v0.4.1).

## <img src="docs/readme/icons/credits.svg" alt="" width="28" align="absmiddle">&nbsp;Credits

- **Terraria** by [Re-Logic](https://terraria.org/).
- [VitaSDK](https://vitasdk.org/), [vita2d](https://github.com/xerpi/libvita2d), [FNA](https://github.com/FNA-XNA/FNA),
  [ILSpy](https://github.com/icsharpcode/ILSpy), [Roslyn](https://github.com/dotnet/roslyn).
- The header uses the [PS Vita photo](https://commons.wikimedia.org/wiki/File:PlayStation-Vita-1101-FL.png) by Evan-Amos (public domain)
  and [Patrick Hand](https://fonts.google.com/specimen/Patrick+Hand) by Patrick Wagesreiter (OFL).
  The pixel icons and ground strips were [drawn for this project](tools/readme_art.py).
- Claude, Codex and Gemini helped write the code under the maintainer's direction.

## <img src="docs/readme/icons/license.svg" alt="" width="28" align="absmiddle">&nbsp;License

The project code uses the [MIT license](LICENSE). See [installer components and sources](docs/COMPONENTS.md) for third-party terms.
Terraria and the artwork in the screenshots belong to Re-Logic. PlayStation and PS Vita are trademarks of Sony Interactive Entertainment.
This fan project is independent of Re-Logic and Sony Interactive Entertainment.

<p align="center"><img src="docs/readme/underground.svg" alt="" width="880"></p>
