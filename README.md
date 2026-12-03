# Voicemeeter Chroma Themes

A pack of 12 themes for **Voicemeeter Banana** and **Voicemeeter Potato**, made for the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod.

Each theme ships with all three bitmaps (`bg`, `bg_cassette` and `bg_settings`) for both editions, plus a matching `colors.yaml`. Most themes also replace the round fader knobs with square or rounded-square ones. The Comp, Gate and Denoiser knobs stay round.

![Inferno on Potato](screenshots/potato_inferno.png)

## Themes

| Theme | Folder name | Style | Fader knob |
|---|---|---|---|
| **Inferno** | `inferno` | Pure black with neon red | Square |
| **Crimson Night** | `crimson_night` | Warm black with deep crimson | Rounded |
| **Ronin** | `ronin` | Black and white with red highlights | Square |
| **Midnight Ocean** | `midnight_ocean` | Deep navy with sky blue | Rounded |
| **Toxic** | `toxic` | Black with radioactive green | Square |
| **Synthwave** | `synthwave` | Retro purple with hot pink and cyan | Rounded |
| **Gold Rush** | `gold_rush` | Black with brushed gold | Square |
| **Arctic** | `arctic` | Cold slate with ice blue and white | Rounded |
| **Sakura** | `sakura` | Dark plum with soft cherry blossom pink | Round |
| **Amethyst** | `amethyst` | Charcoal with royal purple | Square |
| **Ember** | `ember` | Charcoal with glowing orange | Rounded |
| **Mono** | `mono` | Minimal grayscale, no colour at all | Square |

Screenshots of every theme on both editions are in the [`screenshots`](screenshots) folder, or in the [preview gallery](gallery.html) (download the repo and open `gallery.html`).

## Usage

1. Install the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod by following its *Getting Started* steps.
2. Download this theme pack from the [Releases](../../releases) page.
3. Copy the folders inside `themes` to `C:\Users\<USER>\Documents\Voicemeeter\themes\`.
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
| Voicemeeter Potato | 3.1.3.0 |
| Voicemeeter Banana | 2.1.x |
| Voicemeeter (Standard) | Not supported |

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
