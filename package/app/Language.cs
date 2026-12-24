// Languages: English (the texts in the code) and Arabic (the table below). The layout is the same in both.
// The controls translate their own texts, so the code only uses the English ones. {0} = a name, number or message.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

static class L
{
    public static bool Ar;   // Arabic is on
    static string File_ { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceMeeterThemes", "language.txt"); } }
    public static void Load()
    {
        string v = null; try { if (File.Exists(File_)) v = File.ReadAllText(File_).Trim(); } catch { }
        Ar = v != null ? v == "ar" : System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
    }
    public static void Set(bool ar)
    {
        Ar = ar; try { Directory.CreateDirectory(Path.GetDirectoryName(File_)); File.WriteAllText(File_, ar ? "ar" : "en"); } catch { }
    }

    static Dictionary<string, string> exact; static List<KeyValuePair<Regex, string>> patterns;
    static void Build()
    {
        var e = new Dictionary<string, string>(); var p = new List<KeyValuePair<Regex, string>>();
        for (int i = 0; i + 1 < Table.Length; i += 2)
        {
            if (Table[i].Contains("{0}")) p.Add(new KeyValuePair<Regex, string>(new Regex("^" + Regex.Replace(Regex.Escape(Table[i]), @"\\\{\d}", "(.+?)") + "$", RegexOptions.Singleline), Table[i + 1]));
            else e[Table[i]] = Table[i + 1];
        }
        patterns = p; exact = e;
    }
    public static string T(string s)
    {
        if (!Ar || string.IsNullOrEmpty(s)) return s;
        if (exact == null) Build();
        string v; if (exact.TryGetValue(s, out v)) return v;
        foreach (var p in patterns)
        {
            Match m = p.Key.Match(s); if (!m.Success) continue;
            return string.Format(p.Value, m.Groups.Cast<Group>().Skip(1).Select(g => (object)(exact.TryGetValue(g.Value, out v) ? v : g.Value)).ToArray());
        }
        return s;
    }
    static readonly string[] Table = {
        // window
        "Themes", "الثيمات",
        "Ready themes", "ثيمات جاهزة",
        "My themes", "ثيماتي",
        "My themes ({0})", "ثيماتي ({0})",
        "Community", "المجتمع",
        "VoiceMeeter Settings", "إعدادات VoiceMeeter",
        "Found: Voicemeeter {0}", "الموجود: Voicemeeter {0}",
        "Voicemeeter was not found. Install it first (vb-audio.com).", "Voicemeeter غير موجود. ثبّته أولا (vb-audio.com).",
        "Unofficial tool by br4a. Not made by or affiliated with VB-Audio.", "أداة غير رسمية من br4a، وليست من VB-Audio ولا تابعة لها.",
        "Unofficial, not by VB-Audio. Voicemeeter © VB-Audio. All rights reserved.", "أداة غير رسمية وليست من VB-Audio. حقوق Voicemeeter محفوظة لـ VB-Audio.",
        "Discord: {0} (click to copy)", "Discord: {0} (اضغط للنسخ)",
        // themes
        "Voicemeeter restarts for a few seconds when you apply a theme.", "يُعاد تشغيل Voicemeeter لثوانٍ عند تطبيق الثيم.",
        "Voicemeeter was updated. Press Apply once to update your theme.", "تم تحديث Voicemeeter. اضغط تطبيق مرة واحدة لتحديث ثيمك.",
        "Installed! Open BR4A Themes any time from your Desktop or the Start menu.", "تم التثبيت! افتح BR4A Themes متى شئت من سطح المكتب أو قائمة ابدأ.",
        "Updated to v{0}. Enjoy!", "تم التحديث إلى الإصدار {0}. استمتع!",
        "Pick a theme", "اختر ثيم",
        "Apply  {0}", "تطبيق  {0}",
        "Uninstall", "إزالة",
        "Share my theme", "شارك ثيمي",
        "Let everyone use your design ✨", "خلّ الكل يستخدم تصميمك ✨",
        "✓ on now", "✓ مفعّل",
        "Design a theme", "صمم ثيم",
        "Make your own in VoiceMeeter Customizer", "اصنع ثيمك في VoiceMeeter Customizer",
        "Add theme", "أضف ثيم",
        "Pick a theme .zip, or drop it on this window", "اختر ملف zip، أو اسحبه إلى هذه النافذة",
        "Community themes", "ثيمات المجتمع",
        "Themes shared by other people", "ثيمات شاركها أشخاص آخرون",
        "Get the ready themes", "نزّل الثيمات الجاهزة",
        "Click to download them", "اضغط لتنزيلها",
        "Applying {0}... Voicemeeter restarts for a few seconds.", "جارٍ تطبيق {0}... سيُعاد تشغيل Voicemeeter لثوانٍ.",
        "Done! {0} is on. Want to show it? Press Share my theme.", "تم! {0} مفعّل الآن. تريد أن يراه الناس؟ اضغط شارك ثيمي.",
        "Done! {0} is on. Pick another one any time.", "تم! {0} مفعّل الآن. اختر غيره متى شئت.",
        "Something went wrong. Nothing else was changed.", "حدث خطأ. لم يتغير أي شيء آخر.",
        "Cancelled. Nothing was changed.", "أُلغيت العملية. لم يتغير شيء.",
        "The installer files are missing. Extract the whole zip and run VoiceMeeterThemes.exe from that folder.", "ملفات التثبيت ناقصة. فك ضغط الملف كاملا وشغّل VoiceMeeterThemes.exe من ذلك المجلد.",
        "The theme engine stopped with an error (code {0}). See %TEMP%\\VoicemeeterThemes_log.txt", "توقف محرك الثيمات بسبب خطأ (رقم {0}). راجع الملف %TEMP%\\VoicemeeterThemes_log.txt",
        "Uninstall BR4A Themes?\n\nVoicemeeter goes back to its normal look and the files this app added are removed.\nYour own themes (My themes) and your Voicemeeter settings are kept.",
            "إزالة BR4A Themes؟\n\nيرجع Voicemeeter إلى شكله الأصلي وتُحذف الملفات التي أضافها البرنامج.\nثيماتك الخاصة (ثيماتي) وإعدادات Voicemeeter تبقى كما هي.",
        "Putting Voicemeeter back to normal...", "جارٍ إرجاع Voicemeeter إلى شكله الأصلي...",
        "Uninstalled. Voicemeeter is back to normal. Open this app again any time.", "تمت الإزالة ورجع Voicemeeter إلى شكله الأصلي. افتح البرنامج مرة أخرى متى شئت.",
        "Could not uninstall.", "تعذّرت الإزالة.",
        "Add a theme", "إضافة ثيم",
        "Could not add {0}:\n\n{1}", "تعذّرت إضافة {0}:\n\n{1}",
        "No theme was found in that zip.", "لا يوجد ثيم في هذا الملف.",
        "Your theme from VoiceMeeter Customizer is here: {0}. Press Apply to use it.", "وصل ثيمك من VoiceMeeter Customizer: {0}. اضغط تطبيق لاستخدامه.",
        "Added: {0}. Press Apply to use it.", "تمت إضافة {0}. اضغط تطبيق لاستخدامه.",
        // community
        "Share yours", "شارك ثيمك",
        "Pick your theme in My themes, then press Share my theme", "اختر ثيمك من ثيماتي وانشره",
        "Could not load", "تعذّر التحميل",
        "Check your internet, then click here to try again", "تأكد من الإنترنت، ثم اضغط هنا للمحاولة مرة أخرى",
        "Loading...", "جارٍ التحميل...",
        "Getting the community themes", "نجلب ثيمات المجتمع",
        "No themes yet", "لا توجد ثيمات بعد",
        "Be the first one to share a theme!", "كن أول من يشارك ثيم!",
        "Click a theme to add it to My themes.", "اضغط على أي ثيم لإضافته إلى ثيماتي.",
        "Themes made by people who use BR4A Themes.", "ثيمات من صنع مستخدمي BR4A Themes.",
        "{0} by {1}\nClick to add it to My themes", "{0} من {1}\nاضغط لإضافته إلى ثيماتي",
        "{0}\nClick to add it to My themes", "{0}\nاضغط لإضافته إلى ثيماتي",
        "by {0}", "من {0}",
        "Delete from Community", "حذف من المجتمع",
        "Delete {0} from Community for everyone?", "حذف {0} من المجتمع عند الجميع؟",
        "Deleting {0}...", "جارٍ حذف {0}...",
        "Could not delete {0}: {1}", "تعذّر حذف {0}: {1}",
        "Deleted {0} from Community.", "تم حذف {0} من المجتمع.",
        "Adding {0}...", "جارٍ إضافة {0}...",
        "Could not download {0}. Check your internet and try again.", "تعذّر تنزيل {0}. تأكد من الإنترنت وحاول مرة أخرى.",
        "No theme was found in it.", "لا يوجد ثيم بداخله.",
        "Added {0} to My themes. Press Apply to use it.", "تمت إضافة {0} إلى ثيماتي. اضغط تطبيق لاستخدامه.",
        "Could not add {0}: {1}", "تعذّرت إضافة {0}: {1}",
        "Share {0} with everyone who uses BR4A Themes.\n\nYour name (shown with your theme):", "شارك {0} مع كل مستخدمي BR4A Themes.\n\nاسمك (يظهر مع ثيمك):",
        "Could not make a picture of your theme.", "تعذّر إنشاء صورة لثيمك.",
        "Sending {0}...", "جارٍ إرسال {0}...",
        "Your theme is too big to send (more than 9 MB).", "حجم ثيمك أكبر من المسموح (أكثر من 9 ميجابايت).",
        "Too many themes are being sent right now. Try again in a few minutes.", "ثيمات كثيرة تُرسل الآن. حاول بعد دقائق.",
        "The server said no ({0}).", "رفض الخادم الطلب ({0}).",
        "Sent! {0} is now in Community for everyone.", "تم الإرسال! {0} الآن في المجتمع للجميع.",
        "Could not reach the community server.", "تعذّر الاتصال بخادم المجتمع.",
        "Could not reach the community server right now.\n\nShare it on the GitHub page instead?", "تعذّر الاتصال بخادم المجتمع الآن.\n\nتشاركه في صفحة GitHub بدلا من ذلك؟",
        "Not sent.", "لم يُرسل.",
        "Your theme is ready to share!\n\n1.  In the page that opened, click under \"Screenshot\" and press Ctrl+V.\n2.  Drag {0} (on your Desktop) into the page.\n3.  Write anything you like and press \"Start discussion\".\n\nYou need a free GitHub account to post.",
            "ثيمك جاهز للمشاركة!\n\n1.  في الصفحة التي فُتحت، اضغط تحت \"Screenshot\" ثم Ctrl+V.\n2.  اسحب {0} (على سطح المكتب) إلى الصفحة.\n3.  اكتب ما تشاء ثم اضغط \"Start discussion\".\n\nتحتاج حساب GitHub مجاني للنشر.",
        // updates and news
        "Some files are missing. Getting them for you...", "بعض الملفات ناقصة. جارٍ جلبها لك...",
        "Downloading the ready themes... {0}", "جارٍ تنزيل الثيمات الجاهزة... {0}",
        "Downloading the update... {0}", "جارٍ تنزيل التحديث... {0}",
        "Finishing the update...", "جارٍ إكمال التحديث...",
        "New version v{0} is out! You have v{1}.", "نزل الإصدار {0}! الإصدار الذي لديك {1}.",
        "Update now", "حدّث الآن",
        "Download", "تنزيل",
        "Open", "فتح",
        "See themes", "شاهد الثيمات",
        "New: share your theme and get themes made by other people!", "جديد: شارك ثيمك واستخدم ثيمات صنعها غيرك!",
        "Installing the update...", "جارٍ تثبيت التحديث...",
        "The update file looks wrong.", "ملف التحديث غير سليم.",
        "Could not update automatically. Download it here:", "تعذّر التحديث التلقائي. نزّله من هنا:",
        "Something went wrong:\n\n{0}\n\nDetails saved to:\n{1}", "حدث خطأ:\n\n{0}\n\nحُفظت التفاصيل في:\n{1}",
        // VoiceMeeter Settings
        "Restart audio", "إعادة تشغيل الصوت",
        "Fixes crackling or no sound", "يحل التقطيع أو انقطاع الصوت",
        "Open VoiceMeeter", "فتح VoiceMeeter",
        "Bring its window to the front", "إظهار نافذته في المقدمة",
        "Back up settings", "نسخة احتياطية",
        "Save your setup to a file", "احفظ إعداداتك في ملف",
        "Load a backup", "استرجاع نسخة",
        "Bring your setup back", "أرجع إعداداتك المحفوظة",
        "Window and look", "النافذة والشكل",
        "Mouse wheel and apps", "عجلة الماوس والبرامج",
        "Other setting", "إعداد آخر",
        "App colour", "لون البرنامج",
        "Skip registration popup", "تخطّي نافذة التسجيل",
        "Patches VoiceMeeter to remove its registration popup (a backup is kept; turning it off restores the original). Your antivirus may flag it \u2014 that's normal for a patch and it's safe. Needs to run as administrator.", "يعدّل فويس ميتر عشان يشيل نافذة التسجيل (يحفظ نسخة أصلية، وإيقافه يرجّع الأصل). قد ينبّهك مضاد الفيروسات — وهذا طبيعي لأي باتش وآمن. يحتاج تشغيل كمسؤول.",
        "Patching VoiceMeeter (it will restart)...", "يعدّل فويس ميتر (راح يعيد التشغيل)...",
        "Restoring VoiceMeeter (it will restart)...", "يرجّع فويس ميتر للأصل (راح يعيد التشغيل)...",
        "Done. The registration popup is removed.", "تم. نافذة التسجيل انشالت.",
        "Reverted. VoiceMeeter is back to normal.", "تم الإرجاع. فويس ميتر رجع طبيعي.",
        "VoiceMeeter (Potato) was not found.", "ما لقيت فويس ميتر (Potato).",
        "Your VoiceMeeter version isn't supported for this (needs Potato 3.1.3.0).", "نسخة فويس ميتر عندك غير مدعومة لهذا (يحتاج Potato 3.1.3.0).",
        "Could not patch the file.", "ما قدرت أعدّل الملف.",
        "Access denied - run BR4A Themes as administrator and try again.", "الوصول مرفوض — شغّل BR4A Themes كمسؤول وجرّب مرة ثانية.",
        "Window size", "حجم النافذة",
        "Changes right away", "يتغير فورا",
        "Or use your mouse", "أو استخدم الماوس",
        "Drag the bottom-right corner\nof VoiceMeeter in or out", "اسحب زاوية VoiceMeeter السفلية\nاليمنى للداخل أو للخارج",
        "Remember window size", "تذكّر حجم النافذة",
        "Opens at the size you left it", "يفتح بالحجم الذي تركته عليه",
        "Remember window position", "تذكّر مكان النافذة",
        "Opens where you left it", "يفتح في المكان الذي تركته فيه",
        "Text quality", "جودة الخط",
        "How letters look", "شكل الحروف",
        "Sharp", "حاد", "Smooth", "ناعم", "Clear", "واضح", "Best", "الأفضل",
        "Level meters", "عدادات الصوت",
        "Lower uses less CPU", "الأقل أخف على المعالج",
        "15 fps", "15 إطار", "30 fps", "30 إطار", "60 fps", "60 إطار",
        "Fader step", "خطوة الفيدر",
        "Each wheel click", "لكل حركة من العجلة",
        "Fine step", "الخطوة الدقيقة",
        "Wheel with Shift held", "العجلة مع ضغط Shift",
        "Show app name", "إظهار اسم البرنامج",
        "\"Spotify\" instead of the song name (Potato)", "«Spotify» بدل اسم الأغنية (Potato)",
        "Hide apps", "إخفاء برامج",
        "Keep apps off the input strips (Potato)", "لا تظهر في قنوات الإدخال (Potato)",
        "Rename apps", "تغيير أسماء البرامج",
        "Give an app your own name (Potato)", "اختر اسم للبرنامج (Potato)",
        "Edit", "تعديل",
        "Edit ({0})", "تعديل ({0})",
        "Default settings", "الإعدادات الأصلية",
        "Restart to apply", "أعد التشغيل للتطبيق",
        "Every change is saved right away.", "كل تغيير يُحفظ فورا.",
        "VoiceMeeter is now {0}% of its full size.", "حجم VoiceMeeter الآن {0}% من حجمه الكامل.",
        "VoiceMeeter opens at {0}% the next time.", "سيفتح VoiceMeeter بحجم {0}% في المرة القادمة.",
        "Apply any theme once to turn these settings on. The four buttons at the top work already.", "طبّق أي ثيم مرة واحدة لتفعيل هذه الإعدادات. الأزرار الأربعة في الأعلى تعمل الآن.",
        "Saved. Press Restart to apply when you are ready.", "تم الحفظ. اضغط أعد التشغيل للتطبيق عندما تكون جاهزا.",
        "Saved. Press Restart to apply when you are ready (the sound stops for a few seconds).", "تم الحفظ. اضغط أعد التشغيل للتطبيق عندما تكون جاهزا (يتوقف الصوت لثوانٍ).",
        "Saved. VoiceMeeter uses it the next time it opens.", "تم الحفظ. سيُطبّق عند فتح VoiceMeeter في المرة القادمة.",
        "Press Restart to apply once to turn on the new features (the sound stops for a few seconds).", "اضغط أعد التشغيل للتطبيق مرة واحدة لتفعيل المزايا الجديدة (يتوقف الصوت لثوانٍ).",
        "Could not save: {0}", "تعذّر الحفظ: {0}",
        "Could not open the list: {0}", "تعذّر فتح القائمة: {0}",
        "Put these settings back to their defaults?\n\nYour theme, hidden apps and app names are kept.", "إرجاع هذه الإعدادات إلى وضعها الأصلي؟\n\nثيمك والبرامج المخفية وأسماء البرامج تبقى كما هي.",
        "Restarting VoiceMeeter...", "جارٍ إعادة تشغيل VoiceMeeter...",
        "Done! VoiceMeeter is open with your new settings.", "تم! VoiceMeeter مفتوح بإعداداتك الجديدة.",
        "VoiceMeeter is not running. Press Open VoiceMeeter first.", "VoiceMeeter غير مفتوح. اضغط فتح VoiceMeeter أولا.",
        "Restarting the audio engine...", "جارٍ إعادة تشغيل محرك الصوت...",
        "Done! The audio engine was restarted.", "تم! أُعيد تشغيل محرك الصوت.",
        "Opening VoiceMeeter...", "جارٍ فتح VoiceMeeter...",
        "VoiceMeeter is open.", "VoiceMeeter مفتوح.",
        "Saving your settings...", "جارٍ حفظ إعداداتك...",
        "Saved: {0}", "تم الحفظ: {0}",
        "Load {0}?\n\nIt replaces your current VoiceMeeter settings. They are saved first as \"Before last load.xml\" in Documents\\Voicemeeter.",
            "استرجاع {0}؟\n\nسيحل محل إعدادات VoiceMeeter الحالية. نحفظها أولا باسم \"Before last load.xml\" في Documents\\Voicemeeter.",
        "Loading your settings...", "جارٍ استرجاع إعداداتك...",
        "Loaded: {0}", "تم الاسترجاع: {0}",
        "VoiceMeeter did not save the file. Try another folder.", "لم يحفظ VoiceMeeter الملف. جرّب مجلدا آخر.",
        "This Voicemeeter version is too old for this.", "إصدار Voicemeeter لديك قديم ولا يدعم هذا.",
        "VoicemeeterRemote was not found in the Voicemeeter folder.", "ملف VoicemeeterRemote غير موجود في مجلد Voicemeeter.",
        "Could not connect to Voicemeeter.", "تعذّر الاتصال بـ Voicemeeter.",
        "Voicemeeter is not running.", "Voicemeeter غير مفتوح.",
        "Voicemeeter did not accept the command ({0}).", "لم يقبل Voicemeeter الأمر ({0}).",
        "Voicemeeter did not close. Close it yourself and open it again.", "لم يُغلق Voicemeeter. أغلقه بنفسك وافتحه مرة أخرى.",
        "Pick an app, then type the name VoiceMeeter shows for it.", "اختر برنامج، ثم اكتب الاسم الذي يظهر له في VoiceMeeter.",
        "These apps will not show up on the virtual input strips.", "هذه البرامج لن تظهر في قنوات الإدخال الافتراضية.",
        "Add", "إضافة", "Remove", "حذف", "Cancel", "إلغاء", "Save", "حفظ",
    };
}

// a label that translates its text. Arabic is read from right to left but the line still starts on the left, like the rest of the window
// (RightToLeft swaps the two sides, so TopRight means left here)
class TLabel : Label
{
    public TLabel() { if (L.Ar) { RightToLeft = RightToLeft.Yes; TextAlign = ContentAlignment.TopRight; } }
    public override string Text { get { return base.Text; } set { base.Text = L.T(value); } }
}

static class Msg
{
    public static DialogResult Show(string text, string title, MessageBoxButtons b, MessageBoxIcon i)
    {
        return MessageBox.Show(L.T(text), L.T(title), b, i, MessageBoxDefaultButton.Button1, L.Ar ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0);
    }
}
