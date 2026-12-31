# Installation guide

The [README](../README.md#installation) has the short version. This page covers every step, updates and older saves.

- [What you need](#what-you-need)
- [Build on your PC](#build-on-your-pc)
- [Get Terraria 1.4.6.2 from Steam](#get-terraria-1462-from-steam)
- [Transfer to your Vita](#transfer-to-your-vita)
- [Update the port](#update-the-port)
- [Move from 1.4.5.8](#move-from-1458)

## What you need

- Your own Windows copy of **Terraria 1.4.6.2** from [Steam](https://store.steampowered.com/app/105600/Terraria/). GOG copies and all other versions are unsupported.
- A PC with Windows 10/11 x64. Allow 10 GB free.
- A homebrew-enabled Vita with [VitaShell](https://github.com/TheOfficialFloW/VitaShell/releases) and at least 2 GB free on `ux0:`.
- An internet connection for the first build, which downloads tools from GitHub and PyPI.

The build takes about an hour. It creates **both the VPK and the game data** on your PC.

## Build on your PC

1. Download [TerrariaVitaInstaller-win-x64.zip](https://github.com/mole88/terraria-for-vita/releases/download/v0.5.1/TerrariaVitaInstaller-win-x64.zip) (154 MiB).
   Extract the entire ZIP to a local NTFS folder and keep the inner archives intact.
2. Run `TerrariaVitaInstaller.exe` without administrator rights. The installer is unsigned.
3. Set **Output folder** to an empty folder outside the game and installer folders.
4. Under **Game source**, select the folder containing `Terraria.exe` and `Content`.
   If you don't have version 1.4.6.2, [get it from Steam](#get-terraria-1462-from-steam) first.
5. Click **Build for PS Vita**. Once the tools are cached, this works offline.

Keep the EXE and `Content` from the same unmodified copy. The installer rejects every other version.

## Get Terraria 1.4.6.2 from Steam

Use one of these options if 1.4.6.2 is not installed or Steam has already updated the game.

### In the installer

Click **Download 1.4.6.2** and confirm. If asked, scan the QR code in [Steam Mobile](https://store.steampowered.com/mobile).
The installer finds or downloads the required version and starts the build.

Decline any unexpected or suspicious sign-in. If Steam Guard flags the QR sign-in, use the Steam console instead.

### In the Steam console

This option signs in only through the official Steam client.

1. In the Steam desktop client, sign in with the account that owns Terraria.
2. Click **Steam console** and **OK** in the installer.
3. Paste the copied command into Steam and press Enter.

   ```text
   download_depot 105600 105601 7870542231852314838
   ```

4. Wait for the download to finish. Under **Game source**, select the folder shown by Steam, usually
   `steamapps\content\app_105600\depot_105601`.
5. Click **Build for PS Vita**.

## Transfer to your Vita

These steps are for a first installation. If the port is already on your Vita, see [Update the port](#update-the-port).

1. When the installer says **Ready for VitaShell**, click **Open folder**. Connect the Vita via USB or FTP in VitaShell.
2. Copy the whole `terraria-native` folder into `ux0:data/`.
   Check for `ux0:data/terraria-native/steam-329/content/` and `ux0:data/terraria-native/steam-329/music/`.
3. Copy `terraria.vpk` to the Vita, open it in VitaShell and confirm installation.
4. Start **Terraria 1.4.6.2** from LiveArea.

## Update the port

1. Back up `players/` and `worlds/` under `ux0:data/terraria-native/steam-329/`.
2. Copy the new `terraria.vpk` to the Vita and install it with VitaShell.
3. Replace only `content/` and `music/` under `steam-329/` and keep your saves. Delete the old two folders first to free the space.

Always update both. Version 0.5 stores the textures compressed, and a game from 0.4 or older cannot read them.

## Move from 1.4.5.8

Back up `players/` and `worlds/` under `ux0:data/terraria-native/` first. Version 1.4.6.2 is a separate app with its own data.

Your characters and worlds appear in its lists. It saves its own copies and leaves the 1.4.5.8 files unchanged. The new copies cannot go back.
