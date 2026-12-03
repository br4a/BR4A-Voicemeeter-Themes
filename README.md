# Voicemeeter Chroma Themes

A pack of 12 themes for **Voicemeeter Banana** and **Voicemeeter Potato**, made for the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod.

Each theme ships with all three bitmaps (`bg`, `bg_cassette` and `bg_settings`) for both editions, plus a matching `colors.yaml`. Most themes also replace the round fader knobs with square or rounded-square ones. The Comp, Gate and Denoiser knobs stay round.

![All 12 themes on Voicemeeter Potato](screenshots/preview_potato.gif)

<details>
<summary>Banana preview</summary>

![All 12 themes on Voicemeeter Banana](screenshots/preview_banana.gif)

</details>

### Install in one click

Download **[VoicemeeterThemes.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/VoicemeeterThemes.zip)**, extract it and double-click **`Install.bat`**. Pick a theme and press **Apply**. That's it.

![Installer: pick a theme and press Apply](screenshots/installer_demo.gif)

The installer sets up everything for you, including the VoiceMeeter Chroma mod. Your original Voicemeeter files and settings are never changed, and **Restore original Voicemeeter** puts everything back.

### Make your own theme 🎨

Want your own colours? Use **[Voicemeeter Theme Studio](https://github.com/br4a/voicemeeter-theme-studio)**: pick every colour, choose round or square knobs, preview it on **your own Voicemeeter** (just paste a screenshot) and download your theme for Banana and Potato. No install, it runs in your browser.

[![Voicemeeter Theme Studio](https://raw.githubusercontent.com/br4a/voicemeeter-theme-studio/main/docs/demo.gif)](https://github.com/br4a/voicemeeter-theme-studio)

## Themes

| Theme | Style | Fader knob | Preview | Download |
|---|---|---|---|---|
| **Inferno** | Pure black with neon red | Square | [Potato](screenshots/potato_inferno.png) · [Banana](screenshots/banana_inferno.png) | [inferno.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/inferno.zip) |
| **Crimson Night** | Warm black with deep crimson | Rounded | [Potato](screenshots/potato_crimson_night.png) · [Banana](screenshots/banana_crimson_night.png) | [crimson_night.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/crimson_night.zip) |
| **Ronin** | Black and white with red highlights | Square | [Potato](screenshots/potato_ronin.png) · [Banana](screenshots/banana_ronin.png) | [ronin.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/ronin.zip) |
| **Midnight Ocean** | Deep navy with sky blue | Rounded | [Potato](screenshots/potato_midnight_ocean.png) · [Banana](screenshots/banana_midnight_ocean.png) | [midnight_ocean.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/midnight_ocean.zip) |
| **Toxic** | Black with radioactive green | Square | [Potato](screenshots/potato_toxic.png) · [Banana](screenshots/banana_toxic.png) | [toxic.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/toxic.zip) |
| **Synthwave** | Retro purple with hot pink and cyan | Rounded | [Potato](screenshots/potato_synthwave.png) · [Banana](screenshots/banana_synthwave.png) | [synthwave.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/synthwave.zip) |
| **Gold Rush** | Black with brushed gold | Square | [Potato](screenshots/potato_gold_rush.png) · [Banana](screenshots/banana_gold_rush.png) | [gold_rush.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/gold_rush.zip) |
| **Arctic** | Cold slate with ice blue and white | Rounded | [Potato](screenshots/potato_arctic.png) · [Banana](screenshots/banana_arctic.png) | [arctic.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/arctic.zip) |
| **Sakura** | Dark plum with soft cherry blossom pink | Round | [Potato](screenshots/potato_sakura.png) · [Banana](screenshots/banana_sakura.png) | [sakura.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/sakura.zip) |
| **Amethyst** | Charcoal with royal purple | Square | [Potato](screenshots/potato_amethyst.png) · [Banana](screenshots/banana_amethyst.png) | [amethyst.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/amethyst.zip) |
| **Ember** | Charcoal with glowing orange | Rounded | [Potato](screenshots/potato_ember.png) · [Banana](screenshots/banana_ember.png) | [ember.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/ember.zip) |
| **Mono** | Minimal grayscale, no colour at all | Square | [Potato](screenshots/potato_mono.png) · [Banana](screenshots/banana_mono.png) | [mono.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/mono.zip) |

Each theme is a separate download of about 180 KB. Want all of them? Get [vmchroma_themes_pack.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/vmchroma_themes_pack.zip) (about 2 MB).

Screenshots of every theme on both editions are in the [`screenshots`](screenshots) folder, or in the [preview gallery](gallery.html) (download the repo and open `gallery.html`).

## Easy install

1. Download **[VoicemeeterThemes.zip](https://github.com/br4a/voicemeeter-chroma-themes/releases/latest/download/VoicemeeterThemes.zip)** and extract it (right-click > **Extract All**).
2. Double-click **`Install.bat`** and click **Yes** when Windows asks for permission.
3. Click a theme and press **Apply**. Voicemeeter restarts with the new theme.

What the installer does:

- Installs the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod for you (the official v0.3.1 files are included, see [`vendor/vmchroma`](vendor/vmchroma)).
- Creates themed copies next to Voicemeeter (`*_vmchroma.exe`) and points your Voicemeeter Start menu and desktop shortcuts to them. The original Voicemeeter files are never modified.
- Copies the themes to your Documents folder (OneDrive included) and sets your choice in `vmchroma.yaml` (a backup is saved as `vmchroma.yaml.bak`).
- Opens Voicemeeter again as a normal user.

Run it again any time to switch themes. **Restore original Voicemeeter** points the shortcuts back to the normal Voicemeeter.

> [!NOTE]
> Extract the zip first. Running `Install.bat` from inside the zip window does not work.
> Windows or your antivirus may warn you because the mod hooks into Voicemeeter to draw the theme. You can read [`VoicemeeterThemes.ps1`](installer/VoicemeeterThemes.ps1) before running it.
> If Voicemeeter ever stops opening, press **Restore original Voicemeeter** and restart Windows.

The single-theme zips in the table above still contain the small `install.bat` that only copies one theme (for people who already have the mod).

## Manual install

1. Install the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod by following its *Getting Started* steps.
2. Download a theme from the table above, or the full pack, from the [Releases](../../releases) page.
3. Extract the zip and copy the theme folder (for example `inferno`) to `C:\Users\<USER>\Documents\Voicemeeter\themes\`. If you downloaded the full pack, copy the folders inside `themes`.

   > [!TIP]
   > If your Documents folder is synced with OneDrive, use `C:\Users\<USER>\OneDrive\Documents\Voicemeeter\themes\` instead. It is the folder that already contains `vmchroma.yaml` after installing the mod.
4. You should now have, for example:

   ```
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\colors.yaml
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\banana\bg.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\banana\bg_settings.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\banana\bg_cassette.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\potato\bg.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\potato\bg_settings.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\potato\bg_cassette.bmp
   ```

5. Set the theme in `C:\Users\<USER>\Documents\Voicemeeter\vmchroma.yaml`, using the folder name:

   ```yaml
   theme:
     banana: inferno
     potato: inferno
     standard:
   ```

   > [!IMPORTANT]
   > Keep the single space after `:`. Only change the lines under `theme:`. The file has a second `potato:` section further down for other settings.

6. Start Voicemeeter with the VoiceMeeter Chroma mod (search for `VMChroma` in the Start menu).

## Compatibility

| Edition | Tested version |
|---|---|
| Voicemeeter Potato | 3.1.3.0 (x64) |
| Voicemeeter Banana | 2.1.3.0 (x64) |
| Voicemeeter (Standard) | Not supported |

Tested with VoiceMeeter Chroma on Windows 11. On these Voicemeeter versions the mod logs `unable to apply scroll patch`, so the mouse-wheel fader tweak from the mod may not work. This is a mod limitation and does not affect the themes.

## Author

Made by **Bara'a** ([@br4a](https://github.com/br4a)). Contact on [Discord](https://discord.com/users/85310285262356480).

If you like the themes, a ⭐ on the repo helps other people find them.

## Credits

- Bitmaps are recoloured from [Catppuccin Mocha for Voicemeeter](https://github.com/emkaix/voicemeeter-theme-catppuccin-mocha) by **emkaix**, released under CC0 1.0. Thank you!
- Theme support comes from [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) by **emkaix** (GPL-3.0). This repository does not include or modify the mod itself.
- Voicemeeter is made by [VB-Audio Software](https://vb-audio.com/Voicemeeter/).

## Disclaimer

These themes are unofficial and are not affiliated with Voicemeeter or VB-Audio Software in any way. Please do not ask the Voicemeeter Discord or forum for help with them. Open an issue in this repository instead.

## License

The themes (colour palettes, `colors.yaml` files, square knob artwork and the recoloured bitmaps) are © 2026 Bara'a (br4a) and released under the [MIT License](LICENSE). You are free to use, modify and share them, as long as you keep the copyright notice.

Third-party rights:

| Component | Owner | License |
|---|---|---|
| Original Catppuccin Mocha bitmaps these themes are based on | [emkaix](https://github.com/emkaix/voicemeeter-theme-catppuccin-mocha) | CC0 1.0 (public domain) |
| VoiceMeeter Chroma mod (not included here) | [emkaix](https://github.com/emkaix/voicemeeter-chroma) | GPL-3.0 |
| Voicemeeter, its name and user interface | [VB-Audio Software](https://vb-audio.com) | Proprietary. All rights reserved by VB-Audio |
