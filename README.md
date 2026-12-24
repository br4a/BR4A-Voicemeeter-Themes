<p align="center">
  <img src="screenshots/promo.gif" alt="BR4A Themes overview" width="100%">
</p>

<p align="center">
  <img src="screenshots/badges/themes.svg" alt="12 themes">
  <img src="screenshots/badges/voicemeeter.svg" alt="Voicemeeter Standard, Banana and Potato">
  <img src="screenshots/badges/install.svg" alt="One-click install">
  <br>
  <img src="screenshots/badges/windows.svg" alt="Windows 10 and 11">
  <img src="screenshots/badges/free.svg" alt="Free, MIT license">
  <a href="#-community-themes"><img src="screenshots/badges/community.svg" alt="Community themes"></a>
  <a href="#-skip-the-registration-popup"><img src="screenshots/badges/popup.svg" alt="Skip the registration popup"></a>
</p>

<p align="center">
  <a href="https://github.com/br4a/BR4A-Voicemeeter-Themes/releases"><img src="https://img.shields.io/github/downloads/br4a/BR4A-Voicemeeter-Themes/total?style=for-the-badge&label=TOTAL%20DOWNLOADS&labelColor=1c1c26&color=ff8a4d" alt="Total downloads across all versions"></a>
</p>

<h3 align="center">Tired of the same old blue mixer? 💙 ➜ 🔥<br>Give your Voicemeeter some personality.</h3>

**12 hand-tuned themes** for **Voicemeeter Standard**, **Banana** and **Potato**, from neon red to soft sakura pink, plus the original **Catppuccin Mocha**. A **one-click app** does all the work, and **VoiceMeeter Customizer** lets you design your own, with your colours and your pictures. ✨

> [!TIP]
> <a id="-skip-the-registration-popup"></a>**Skip the registration popup:** the app can remove Voicemeeter's "please register" popup for you, so it never shows up again. Turn it on from **VoiceMeeter Settings → Other setting** inside the app. A backup is kept, and turning it off restores the original. It needs to run as administrator, and your antivirus may warn you — that is normal for this kind of patch, and it is safe.

<div dir="rtl">

### 🇸🇦 ثيمات فويس ميتر بالعربي

**ثيمات فويس ميتر (Voicemeeter)** مجانية لـ **فويس ميتر بنانا، وبوتيتو، وستاندرد**: 12 ثيم جاهز، من الأحمر النيون لين الوردي الساكورا. **تطبيق بضغطة وحدة** يغيّر شكل وألوان الفويس ميتر بدون ما تلمس ملفاته الأصلية، و**مصمم ثيمات** تسوي فيه ثيمك الخاص بألوانك وصورك، وتشوفه على الفويس ميتر الحقيقي قبل ما تركّبه.

> [!TIP]
> **تخطّي نافذة التسجيل:** التطبيق يقدر يشيل نافذة "التسجيل" المزعجة في الفويس ميتر عنك، فما تطلع لك مرة ثانية. فعّلها من **VoiceMeeter Settings ← Other setting** داخل التطبيق. تنحفظ نسخة أصلية، وإيقافها يرجّع الأصل. تحتاج تشغيل كمسؤول، وقد ينبّهك مضاد الفيروسات — وهذا طبيعي لأي باتش وآمن.

**طريقة التركيب:**
1. نزّل **[VoiceMeeterThemes.zip](https://github.com/br4a/BR4A-Voicemeeter-Themes/releases/latest/download/VoiceMeeterThemes.zip)** وفك الضغط (كليك يمين ← **Extract All**).
2. شغّل **`VoiceMeeterThemes.exe`**.
3. اختار الثيم واضغط **Apply**، وبعدها **Yes**. الفويس ميتر يعيد التشغيل بالثيم الجديد.

**تبي تصمم ثيمك؟** افتح **[مصمم الثيمات (VoiceMeeter Customizer)](https://br4a.github.io/BR4A-Voicemeeter-Themes/customizer/)** في المتصفح، واختار ألوانك وصورك، ونزّل ثيمك جاهز.

وإذا تبي ترجع الفويس ميتر زي ما كان، اضغط **Uninstall** في التطبيق.

</div>

## ⚡ Install in one click

1. Download **[VoiceMeeterThemes.zip](https://github.com/br4a/BR4A-Voicemeeter-Themes/releases/latest/download/VoiceMeeterThemes.zip)** and extract it (right-click > **Extract All**).
2. Double-click **`VoiceMeeterThemes.exe`**.
3. Pick a theme and press **Apply**, then **Yes** when Windows asks for permission. Voicemeeter restarts with the new theme.

Your original Voicemeeter files and settings are never changed, and **Uninstall** puts everything back.

<details>
<summary>What the app does</summary>

- Installs the theme engine (a modified [VoiceMeeter Chroma](package/vendor/vmchroma), see [License](#-license)).
- Creates themed copies next to Voicemeeter (`*_vmchroma.exe`) and points your Start menu, desktop and "Run on Windows startup" entries to them. The original Voicemeeter files are never modified.
- Copies the themes to your Documents folder (OneDrive included) and sets your choice in `vmchroma.yaml` (a backup is saved as `vmchroma.yaml.bak`).
- Opens Voicemeeter again as a normal user.

</details>

> [!NOTE]
> Extract the zip first. If you run the app from inside the zip, it downloads its missing files by itself.
> Windows may say "Windows protected your PC" because the app is not code-signed: click **More info** > **Run anyway**. Your antivirus may also warn you because the mod hooks into Voicemeeter to draw the theme. The full source is here: the app [`app/VoiceMeeterThemes.cs`](package/app/VoiceMeeterThemes.cs) and the engine [`VoicemeeterThemes.ps1`](package/installer/VoicemeeterThemes.ps1).
> If Voicemeeter ever stops opening, press **Uninstall** and restart Windows.

🔄 **Updated Voicemeeter?** Open the app and press **Apply** once.

## 📱 The app: BR4A Themes

- **Ready themes:** all the themes below, one click to apply.
- **My themes:** every theme you made or added. **Design a theme** opens VoiceMeeter Customizer, **Add theme** takes a theme `.zip` (or drop it on the window).
- **Community:** themes other people shared. Click one to add it to My themes.
- **Share my theme:** puts your theme in the Community in one click, for everyone right away.
- **VoiceMeeter Settings:** change the window size, text quality, mouse-wheel step and app names, pick the **app's accent colour**, and under **Other setting** turn on **Skip the registration popup** to remove Voicemeeter's "please register" window.
- **Updates and news:** the app tells you when a new version is out, and updates itself.

## 🛠️ Make your own theme

**[VoiceMeeter Customizer](https://br4a.github.io/BR4A-Voicemeeter-Themes/customizer/)** runs in your browser:

- **Every colour:** background, panels, text and every accent, with a live preview that matches Voicemeeter.
- **Knobs and fader handles:** round or square, with the corner roundness you like.
- **Your pictures:** a banner, the corner, the Reverb / Delay buttons, and **a different picture for each channel** and each virtual input.
- **Your name** instead of "Potato" / "Banana", in one of 9 fonts, or your own logo.
- **Open my theme:** pick one of your themes and keep working on it.

Press **Add to BR4A Themes** and your theme shows up in the app, ready to apply.

[![VoiceMeeter Customizer](customizer/docs/demo.gif)](https://br4a.github.io/BR4A-Voicemeeter-Themes/customizer/)

<h3 align="center">👉 <a href="https://br4a.github.io/BR4A-Voicemeeter-Themes/customizer/">Open VoiceMeeter Customizer</a></h3>

## 🎨 Themes

| Theme | Style | Fader knob | Preview |
|---|---|---|---|
| <img src="https://img.shields.io/badge/%20-%20-ff1a3c?style=flat-square" height="14" alt=""> 🔥 **Inferno** | Pure black with neon red | Square | [Potato](screenshots/potato_inferno.png) · [Banana](screenshots/banana_inferno.png) |
| <img src="https://img.shields.io/badge/%20-%20-c1121f?style=flat-square" height="14" alt=""> 🌙 **Crimson Night** | Warm black with deep crimson | Rounded | [Potato](screenshots/potato_crimson_night.png) · [Banana](screenshots/banana_crimson_night.png) |
| <img src="https://img.shields.io/badge/%20-%20-f5f5f5?style=flat-square" height="14" alt=""> ⚔️ **Ronin** | Black and white with red highlights | Square | [Potato](screenshots/potato_ronin.png) · [Banana](screenshots/banana_ronin.png) |
| <img src="https://img.shields.io/badge/%20-%20-3ea6ff?style=flat-square" height="14" alt=""> 🌊 **Midnight Ocean** | Deep navy with sky blue | Rounded | [Potato](screenshots/potato_midnight_ocean.png) · [Banana](screenshots/banana_midnight_ocean.png) |
| <img src="https://img.shields.io/badge/%20-%20-39ff14?style=flat-square" height="14" alt=""> ☢️ **Toxic** | Black with radioactive green | Square | [Potato](screenshots/potato_toxic.png) · [Banana](screenshots/banana_toxic.png) |
| <img src="https://img.shields.io/badge/%20-%20-ff2bd6?style=flat-square" height="14" alt=""> 🌆 **Synthwave** | Retro purple with hot pink and cyan | Rounded | [Potato](screenshots/potato_synthwave.png) · [Banana](screenshots/banana_synthwave.png) |
| <img src="https://img.shields.io/badge/%20-%20-e8b923?style=flat-square" height="14" alt=""> 🏆 **Gold Rush** | Black with brushed gold | Square | [Potato](screenshots/potato_gold_rush.png) · [Banana](screenshots/banana_gold_rush.png) |
| <img src="https://img.shields.io/badge/%20-%20-9be7ff?style=flat-square" height="14" alt=""> ❄️ **Arctic** | Cold slate with ice blue and white | Rounded | [Potato](screenshots/potato_arctic.png) · [Banana](screenshots/banana_arctic.png) |
| <img src="https://img.shields.io/badge/%20-%20-ff9ec7?style=flat-square" height="14" alt=""> 🌸 **Sakura** | Dark plum with soft cherry blossom pink | Round | [Potato](screenshots/potato_sakura.png) · [Banana](screenshots/banana_sakura.png) |
| <img src="https://img.shields.io/badge/%20-%20-9d4edd?style=flat-square" height="14" alt=""> 💜 **Amethyst** | Charcoal with royal purple | Square | [Potato](screenshots/potato_amethyst.png) · [Banana](screenshots/banana_amethyst.png) |
| <img src="https://img.shields.io/badge/%20-%20-ff6b00?style=flat-square" height="14" alt=""> 🧡 **Ember** | Charcoal with glowing orange | Rounded | [Potato](screenshots/potato_ember.png) · [Banana](screenshots/banana_ember.png) |
| <img src="https://img.shields.io/badge/%20-%20-bdbdbd?style=flat-square" height="14" alt=""> 🖤 **Mono** | Minimal grayscale, no colour at all | Square | [Potato](screenshots/potato_mono.png) · [Banana](screenshots/banana_mono.png) |
| <img src="https://img.shields.io/badge/%20-%20-cba6f7?style=flat-square" height="14" alt=""> 🐱 **Catppuccin Mocha** | The original pastel theme by [emkaix](https://github.com/emkaix/voicemeeter-theme-catppuccin-mocha) (Banana and Potato) | Round | [Original](https://github.com/emkaix/voicemeeter-theme-catppuccin-mocha) |

Screenshots of every theme on both editions are in the [`screenshots`](screenshots) folder, or in the [preview gallery](screenshots/gallery.html) (download the repo and open `screenshots/gallery.html`).

## 🌍 Community themes

Open the app and go to the **Community** tab: click a theme and it is added to **My themes**.

Made a theme you love? Select it in **My themes** and press **Share my theme**, and it shows up in the Community tab for everyone. The project is new, so be one of the first! :)

## 🔧 Manual install

Prefer to install it yourself instead of using the one-click app? No problem, you can do it by hand: 👇

1. Install the [VoiceMeeter Chroma](https://github.com/emkaix/voicemeeter-chroma) mod by following its *Getting Started* steps. For themes that give each channel its own picture (a `slots` folder), use [the BR4A version](https://github.com/br4a/voicemeeter-chroma) instead.
2. Download **[VoiceMeeterThemes.zip](https://github.com/br4a/BR4A-Voicemeeter-Themes/releases/latest/download/VoiceMeeterThemes.zip)** and extract it.
3. Open the `themes` folder inside it and copy the theme you want (for example `inferno`) to `C:\Users\<USER>\Documents\Voicemeeter\themes\`.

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
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\default\bg.bmp           (Voicemeeter Standard)
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\default\bg_settings.bmp
   C:\Users\<USER>\Documents\Voicemeeter\themes\inferno\default\bg_cassette.bmp
   ```

5. Set the theme in `C:\Users\<USER>\Documents\Voicemeeter\vmchroma.yaml`, using the folder name:

   ```yaml
   theme:
     default: inferno
     banana: inferno
     potato: inferno
   ```

   > [!IMPORTANT]
   > Keep the single space after `:`. Only change the lines under `theme:`. The file has a second `potato:` section further down for other settings.
   > For **Voicemeeter Standard** the key is `default:`, not `standard:` (add the `default:` line if it is missing).

6. Start Voicemeeter with the VoiceMeeter Chroma mod (search for `VMChroma` in the Start menu).

## ✅ Compatibility

| Edition | Tested version |
|---|---|
| Voicemeeter Potato | 3.1.3.0 (x64) |
| Voicemeeter Banana | 2.1.3.0 (x64) |
| Voicemeeter Standard | 1.1.3.0 (x64) |

Tested on Windows 11, on the latest Voicemeeter versions.

> [!NOTE]
> **Windows 10:** not tested yet, but it should work. Everything the app uses (.NET Framework 4.8, PowerShell 5.1) is built into Windows 10, and the theme engine itself supports Windows 10.
> A few things you might notice:
> - With display scaling at 125% or higher, some text in the app window may look a bit cut off. It still works normally.
> - Very old Windows 10 versions that were never updated may not run the app. Update Windows first.
>
> If something doesn't work, press **Uninstall** to put everything back and [open an issue](../../issues) so it can be fixed.

> [!NOTE]
> **Where is your Voicemeeter?** The installer finds Voicemeeter in its default folder (`C:\Program Files (x86)\VB\Voicemeeter`) or in the folder you picked when you installed it. It can't find it if you **moved** the Voicemeeter folder yourself after installing, or if you use a **portable copy** (copied, not installed). In that case, install Voicemeeter again in the folder you want.

## 🐞 Known issues

- **`unable to apply scroll patch` in the VoiceMeeter Chroma log:** harmless, everything works.

## 👤 Author

Made by [br4a](https://github.com/br4a). Contact on [Discord](https://discord.com/users/85310285262356480).

If you like it, a ⭐ on the repo helps other people find it.

## ⚠️ Disclaimer

> [!IMPORTANT]
> This project is **not an official VB-Audio release**. It is not affiliated with, endorsed by or supported by VB-Audio Software.

Please do not ask the Voicemeeter Discord or forum for help with these themes. [Open an issue](../../issues) in this repository instead.

## 📜 License

The app, the themes (colour palettes, `colors.yaml` files, knob and handle artwork and the recoloured bitmaps) and VoiceMeeter Customizer are © 2026 br4a and released under the [MIT License](LICENSE). You are free to use, modify and share them, as long as you keep the copyright notice.

Third-party rights:

| Component | Owner | License |
|---|---|---|
| Original Catppuccin Mocha bitmaps these themes are based on, and the included Catppuccin Mocha theme | [emkaix](https://github.com/emkaix/voicemeeter-theme-catppuccin-mocha) | CC0 1.0 (public domain) |
| VoiceMeeter Chroma mod (included in the app, modified by br4a so every channel can have its own picture, [modified source](https://github.com/br4a/voicemeeter-chroma)) | [emkaix](https://github.com/emkaix/voicemeeter-chroma) | GPL-3.0 |
| Voicemeeter, its name and user interface | [VB-Audio Software](https://vb-audio.com) | Proprietary. All rights reserved by VB-Audio |
| Example pictures in the demo GIFs (Jujutsu Kaisen artwork) | Gege Akutami / Shueisha | Not covered by the MIT License. Shown only to demonstrate the pictures feature. All rights reserved by their owners |
