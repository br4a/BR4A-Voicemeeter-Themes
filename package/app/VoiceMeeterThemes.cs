// VoiceMeeter Themes - by br4a - https://github.com/br4a/BR4A-Voicemeeter-Themes
// The app: pick a ready theme or one of your own, add themes made by other people, design your own and share it.
// Applying and uninstalling is done by the bundled engine (installer\VoicemeeterThemes.ps1, the same one Install.bat used),
// so the original Voicemeeter files are never changed. Updates and announcements are read from the GitHub repository.
// Build: app\build.bat (uses the C# compiler that comes with Windows, no SDK needed).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("BR4A Themes")]
[assembly: System.Reflection.AssemblyProduct("BR4A Themes")]
[assembly: System.Reflection.AssemblyCompany("br4a")]
[assembly: System.Reflection.AssemblyCopyright("(c) 2026 br4a - MIT License")]
[assembly: System.Reflection.AssemblyVersion("1.2.2.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.2.2.0")]

static class App
{
    public const string Version = "1.2.2";
    public const string Repo = "br4a/BR4A-Voicemeeter-Themes";
    public const string RepoUrl = "https://github.com/br4a/BR4A-Voicemeeter-Themes";
    // these can be changed from announcements.json in the repository (no app update needed)
    public static string CustomizerUrl = "https://br4a.github.io/BR4A-Voicemeeter-Themes/customizer/";
    public static string CommunityUrl = "https://github.com/br4a/BR4A-Voicemeeter-Themes/discussions/categories/show-and-tell";
    public static string GithubUrl = "https://github.com/br4a", Discord = "eightevils";
    public static string IssuesUrl = "https://github.com/br4a/BR4A-Voicemeeter-Themes/issues/new";
    // community themes: approved ones are read from this repository; config.json there holds the current upload address
    public static string CommunityData = "https://raw.githubusercontent.com/br4a/BR4A-Themes-Community/main";
    public const string ShareUrl = "https://github.com/br4a/BR4A-Voicemeeter-Themes/discussions/new?category=show-and-tell";
    public const string NewsUrl = "https://raw.githubusercontent.com/br4a/BR4A-Voicemeeter-Themes/main/announcements.json";
    public static readonly string[] Builtin = { "inferno", "crimson_night", "ronin", "midnight_ocean", "toxic", "synthwave",
                                                "gold_rush", "arctic", "sakura", "amethyst", "ember", "mono", "catppuccin_mocha" };

    public static string SelectOnStart; public static bool Installed, Updated;
    public static int StartTab = -1; public static Point? StartAt;   // kept when the language is changed

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles(); L.Load(); UI.LoadAccent();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += (s, e) => Fail(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (s, e) => Fail(e.ExceptionObject as Exception);
        string[] a = Environment.GetCommandLineArgs();
        SelectOnStart = Arg(a, "--select"); Installed = a.Contains("--installed"); Updated = a.Contains("--updated");
        string cleanup = Arg(a, "--cleanup"), here = AppDomain.CurrentDomain.BaseDirectory;
        if (Setup.IsInstalled(here))
        {
            try { File.Delete(Setup.Exe + ".old"); } catch { }
            Setup.EnsureDesktopShortcut();   // keep the desktop shortcut forever
            if (cleanup != null) Setup.CleanupLater(cleanup);
            if (Installed || Updated) new Thread(() => { Thread.Sleep(2500); Setup.CleanDownloads(cleanup); }) { IsBackground = true }.Start();
        }
        else if (Setup.IsPackage(here))
        {
            // first start from the extracted zip: install into the user's programs folder, add shortcuts, start from there
            try
            {
                string own = Setup.OwnTheme(here);
                Setup.CopyPackage(here); Setup.Shortcuts();
                Process.Start(Setup.Exe, "--installed --cleanup \"" + here.TrimEnd('\\') + "\"" + (own != null ? " --select \"" + own + "\"" : ""));
                return;
            }
            catch (Exception ex) { Log(ex); }   // could not install: just run from here
        }
        // one window only: a second start (shortcut, or the website opening br4athemes://) just brings the open one to the front
        bool fresh; var one = new Mutex(true, "BR4AThemes_single_instance", out fresh);
        if (!fresh && !(Installed || Updated)) { Bridge.Ping("/focus"); return; }
        if (!fresh) { try { one.WaitOne(8000); } catch (AbandonedMutexException) { } }   // the old copy is closing after an update
        if (Setup.IsInstalled(here)) Setup.RegisterProtocol();
        if (a.Contains("--settings")) StartTab = 3;
        try
        {
            MainForm f;
            do { f = new MainForm(); Application.Run(f); SelectOnStart = null; Installed = Updated = false; } while (f.Again);   // again = the language was changed
        }
        catch (Exception ex) { Fail(ex); }
        GC.KeepAlive(one);
    }
    static string Arg(string[] a, string name) { int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
    public static void Log(Exception ex)
    {
        try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "VoiceMeeterThemes_app_log.txt"), DateTime.Now.ToString("s") + " " + ex + Environment.NewLine); } catch { }
    }
    static void Fail(Exception ex)
    {
        string log = Path.Combine(Path.GetTempPath(), "VoiceMeeterThemes_app_log.txt");
        try { File.AppendAllText(log, DateTime.Now.ToString("s") + " " + ex + Environment.NewLine); } catch { }
        Msg.Show("Something went wrong:\n\n" + (ex == null ? "unknown error" : ex.Message) + "\n\nDetails saved to:\n" + log,
                        "BR4A Themes", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    public static string Title(string name)
    {
        return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('_', ' '));
    }
    public static void Open(string url) { try { Process.Start(url); } catch { } }
}

// ---------- install into %LOCALAPPDATA%\Programs, shortcuts, self-update ----------
static class Setup
{
    public static readonly string InstallDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "VoiceMeeterThemes");
    public static string Exe { get { return Path.Combine(InstallDir, "VoiceMeeterThemes.exe"); } }
    public static string MyThemes { get { return Path.Combine(Documents(), "Voicemeeter", "themes"); } }
    static string Norm(string p) { return Path.GetFullPath(p).TrimEnd('\\'); }
    public static bool IsInstalled(string dir) { return string.Equals(Norm(dir), Norm(InstallDir), StringComparison.OrdinalIgnoreCase); }
    // an extracted VoiceMeeter Themes / Customizer download (never the source repository)
    public static bool IsPackage(string dir)
    {
        return File.Exists(Path.Combine(dir, "VoiceMeeterThemes.exe")) && File.Exists(Path.Combine(dir, "installer", "VoicemeeterThemes.ps1"))
            && !Directory.Exists(Path.Combine(dir, ".git")) && !Directory.Exists(Path.Combine(dir, "app"));
    }
    public static string OwnTheme(string dir)   // the theme a VoiceMeeter Customizer download brings
    {
        string th = Path.Combine(dir, "themes"); if (!Directory.Exists(th)) return null;
        return Directory.GetDirectories(th).Select(Path.GetFileName).FirstOrDefault(n => Array.IndexOf(App.Builtin, n.ToLowerInvariant()) < 0);
    }
    static Version FileVer(string exe) { try { return Version.Parse(FileVersionInfo.GetVersionInfo(exe).FileVersion); } catch { return new Version(0, 0); } }
    public static void CopyPackage(string src)
    {
        Directory.CreateDirectory(InstallDir);
        // never put an older app over a newer one (e.g. an old Customizer download); the themes are still added
        bool program = !File.Exists(Exe) || FileVer(Path.Combine(src, "VoiceMeeterThemes.exe")) >= FileVer(Exe);
        if (program)
        {
            foreach (string name in new[] { "VoiceMeeterThemes.exe", "Install.bat", "LICENSE.txt", "NOTICE.md" })
            {
                string f = Path.Combine(src, name), dst = Path.Combine(InstallDir, name); if (!File.Exists(f)) continue;
                if (name == "VoiceMeeterThemes.exe" && File.Exists(dst))   // a running exe can be renamed, not overwritten
                {
                    try { if (File.Exists(dst + ".old")) File.Delete(dst + ".old"); } catch { }
                    try { File.Move(dst, dst + ".old"); } catch { }
                }
                SafeCopy(f, dst);
            }
            CopyDir(Path.Combine(src, "installer"), Path.Combine(InstallDir, "installer"));
            CopyDir(Path.Combine(src, "vendor"), Path.Combine(InstallDir, "vendor"));
        }
        string th = Path.Combine(src, "themes"); if (!Directory.Exists(th)) return;
        foreach (string d in Directory.GetDirectories(th))
        {
            string n = Path.GetFileName(d);
            if (Array.IndexOf(App.Builtin, n.ToLowerInvariant()) >= 0) CopyDir(d, Path.Combine(InstallDir, "themes", n));
            else
            {   // your own theme goes to "My themes"
                CopyDir(d, Path.Combine(MyThemes, n));
                string jpg = Path.Combine(src, "installer", "thumbs", n + ".jpg");
                if (File.Exists(jpg)) SafeCopy(jpg, Path.Combine(MyThemes, n, "preview.jpg"));
            }
        }
    }
    // overwrite even read-only files (some zip tools mark files read-only), and never leave the copy read-only
    static void SafeCopy(string src, string dst)
    {
        if (File.Exists(dst)) File.SetAttributes(dst, FileAttributes.Normal);
        File.Copy(src, dst, true); File.SetAttributes(dst, FileAttributes.Normal);
    }
    // version of the installed engine; it differs from the app's when an update stopped half way
    public static string EngineVersion()
    {
        try { var m = Regex.Match(File.ReadAllText(Path.Combine(InstallDir, "installer", "VoicemeeterThemes.ps1")), "\\$AppVersion\\s*=\\s*'([0-9.]+)'"); return m.Success ? m.Groups[1].Value : null; }
        catch { return null; }
    }
    static void CopyDir(string src, string dst)
    {
        if (!Directory.Exists(src)) return;
        Directory.CreateDirectory(dst);
        foreach (string f in Directory.GetFiles(src)) SafeCopy(f, Path.Combine(dst, Path.GetFileName(f)));
        foreach (string d in Directory.GetDirectories(src)) CopyDir(d, Path.Combine(dst, Path.GetFileName(d)));
    }
    // br4athemes:// links (from VoiceMeeter Customizer) open this app
    public static void RegisterProtocol()
    {
        try
        {
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Classes\br4athemes"))
            {
                k.SetValue("", "URL:BR4A Themes"); k.SetValue("URL Protocol", "");
                using (var i = k.CreateSubKey("DefaultIcon")) i.SetValue("", "\"" + Exe + "\",0");
                using (var c = k.CreateSubKey(@"shell\open\command")) c.SetValue("", "\"" + Exe + "\" \"%1\"");
            }
        }
        catch (Exception ex) { App.Log(ex); }
    }
    static string DesktopLnk { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "BR4A Themes.lnk"); } }
    public static void Shortcuts()
    {
        foreach (string folder in new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Environment.GetFolderPath(Environment.SpecialFolder.Programs) })
            MakeShortcut(folder);
    }
    // keep the desktop shortcut forever: re-create it on every start if the user (or a cleanup tool) removed it
    public static void EnsureDesktopShortcut()
    {
        try { if (!File.Exists(DesktopLnk)) MakeShortcut(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)); } catch (Exception ex) { App.Log(ex); }
    }
    static void MakeShortcut(string folder)
    {
        try { File.Delete(Path.Combine(folder, "VoiceMeeter Themes.lnk")); } catch { }   // the old name
        try
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell"); object sh = Activator.CreateInstance(t);
            object lnk = t.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, sh, new object[] { Path.Combine(folder, "BR4A Themes.lnk") });
            Type lt = lnk.GetType(); var set = System.Reflection.BindingFlags.SetProperty;
            lt.InvokeMember("TargetPath", set, null, lnk, new object[] { Exe });
            lt.InvokeMember("WorkingDirectory", set, null, lnk, new object[] { InstallDir });
            lt.InvokeMember("IconLocation", set, null, lnk, new object[] { Exe + ",0" });
            lt.InvokeMember("Description", set, null, lnk, new object[] { "BR4A Themes by br4a" });
            lt.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, lnk, null);
        }
        catch (Exception ex) { App.Log(ex); }
    }
    [DllImport("shell32.dll")] static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid id, uint flags, IntPtr token, out IntPtr path);
    static string Downloads()
    {
        IntPtr p; if (SHGetKnownFolderPath(new Guid("374DE290-123F-4565-9164-39C4925E467B"), 0, IntPtr.Zero, out p) != 0) return null;
        try { return Marshal.PtrToStringUni(p); } finally { Marshal.FreeCoTaskMem(p); }
    }
    // The exact Documents folder VoiceMeeter Chroma reads vmchroma.yaml from: Chroma uses SHGetKnownFolderPath(FOLDERID_Documents),
    // so the app must use the same API - otherwise, when Documents is moved into OneDrive, the app writes one file and Chroma reads another.
    public static string Documents()
    {
        IntPtr p;
        if (SHGetKnownFolderPath(new Guid("FDD39AD0-238F-46AF-ADB4-6C85480369C7"), 0, IntPtr.Zero, out p) == 0)
        {
            try { string s = Marshal.PtrToStringUni(p); if (!string.IsNullOrEmpty(s)) return s; }
            finally { Marshal.FreeCoTaskMem(p); }
        }
        return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }
    // old copies in Downloads (zips and extracted folders of VoiceMeeter Themes, any version) go to the Recycle Bin
    public static void CleanDownloads(string keep)
    {
        string dl = Downloads(); if (dl == null || !Directory.Exists(dl)) return;
        foreach (string z in Directory.GetFiles(dl, "VoiceMeeterThemes*.zip"))
        {
            try
            {
                bool ours; using (var a = ZipFile.OpenRead(z)) ours = a.Entries.Any(e => e.FullName.EndsWith("installer/VoicemeeterThemes.ps1", StringComparison.OrdinalIgnoreCase));
                if (ours) Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(z, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
            }
            catch (Exception ex) { App.Log(ex); }
        }
        foreach (string d in Directory.GetDirectories(dl, "VoiceMeeterThemes*"))
        {
            try
            {
                // the package itself, or "Extract All" style VoiceMeeterThemes\VoiceMeeterThemes
                bool ours = OldPackage(d) || Directory.GetDirectories(d).Any(OldPackage) && Directory.GetFileSystemEntries(d).Length == 1;
                if (!ours || (keep != null && Norm(keep).StartsWith(Norm(d), StringComparison.OrdinalIgnoreCase))) continue;
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteDirectory(d, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
            }
            catch (Exception ex) { App.Log(ex); }
        }
    }
    static bool OldPackage(string d)   // any version of the download: has the engine, never the source repository
    {
        return File.Exists(Path.Combine(d, "installer", "VoicemeeterThemes.ps1")) && File.Exists(Path.Combine(d, "Install.bat"))
            && !Directory.Exists(Path.Combine(d, ".git")) && !Directory.Exists(Path.Combine(d, "app"));
    }
    // remove the folder the zip was extracted to, once the copy that ran from it has closed
    public static void CleanupLater(string dir)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir) || IsInstalled(dir) || !IsPackage(dir)) return;
        new Thread(() =>
        {
            for (int i = 0; i < 40; i++)
            {
                try { Directory.Delete(dir, true); break; } catch { Thread.Sleep(250); }
            }
            // "Extract All" makes VoiceMeeterThemes\VoiceMeeterThemes: remove the empty outer folder too
            string parent = Path.GetDirectoryName(dir.TrimEnd('\\'));
            if (parent != null && Path.GetFileName(parent).StartsWith("VoiceMeeterThemes", StringComparison.OrdinalIgnoreCase))
                for (int i = 0; i < 20; i++)
                {
                    try { if (!Directory.Exists(parent)) break; if (!Directory.EnumerateFileSystemEntries(parent).Any()) { Directory.Delete(parent); break; } } catch { }
                    Thread.Sleep(250);   // the inner folder can take a moment to disappear
                }
        }) { IsBackground = false }.Start();
    }
}

// ---------- the website talks to the app: http://127.0.0.1:47321 (only on this PC, only from VoiceMeeter Customizer) ----------
static class Bridge
{
    public const int Port = 47321;
    public static Func<byte[], List<string>> OnTheme;   // set by the window: adds a theme zip, returns the names
    public static Action OnFocus; static bool started;
    public static void Ping(string path)
    {
        try { using (var c = new TcpClient()) { c.Connect(IPAddress.Loopback, Port); var b = Encoding.ASCII.GetBytes("GET " + path + " HTTP/1.1\r\nHost: 127.0.0.1\r\n\r\n"); c.GetStream().Write(b, 0, b.Length); c.GetStream().ReadByte(); } } catch { }
    }
    public static void Start()
    {
        if (started) return; started = true;
        new Thread(() =>
        {
            TcpListener l;
            try { l = new TcpListener(IPAddress.Loopback, Port); l.Start(); } catch (Exception ex) { App.Log(ex); return; }
            while (true)
            {
                try { var c = l.AcceptTcpClient(); ThreadPool.QueueUserWorkItem(_ => Handle(c)); } catch { Thread.Sleep(200); }
            }
        }) { IsBackground = true }.Start();
    }
    static bool Allowed(string origin)
    {
        if (origin == null || origin == "null") return true;   // the offline Customizer (index.html opened from a folder)
        return origin == "https://br4a.github.io" || Regex.IsMatch(origin, "^http://(localhost|127\\.0\\.0\\.1)(:\\d+)?$");
    }
    static void Handle(TcpClient c)
    {
        using (c)
        {
            try
            {
                var s = c.GetStream(); s.ReadTimeout = 15000;
                var head = new List<byte>(); int b;
                while ((b = s.ReadByte()) >= 0) { head.Add((byte)b); int n = head.Count; if (n >= 4 && head[n - 4] == 13 && head[n - 3] == 10 && head[n - 2] == 13 && head[n - 1] == 10) break; if (n > 16384) return; }
                string[] lines = Encoding.ASCII.GetString(head.ToArray()).Split(new[] { "\r\n" }, StringSplitOptions.None);
                string[] first = lines[0].Split(' '); if (first.Length < 2) return;
                string method = first[0], path = first[1].Split('?')[0];
                var h = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string ln in lines.Skip(1)) { int i = ln.IndexOf(':'); if (i > 0) h[ln.Substring(0, i).Trim()] = ln.Substring(i + 1).Trim(); }
                string origin; h.TryGetValue("Origin", out origin);
                string cors = "Access-Control-Allow-Origin: " + (origin ?? "*") + "\r\nAccess-Control-Allow-Methods: GET, POST, OPTIONS\r\nAccess-Control-Allow-Headers: Content-Type\r\nAccess-Control-Allow-Private-Network: true\r\nVary: Origin\r\n";
                Action<int, string> reply = (code, body) =>
                {
                    byte[] bb = Encoding.UTF8.GetBytes(body ?? "");
                    byte[] hh = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + (code == 200 ? " OK" : code == 204 ? " No Content" : " Error") + "\r\n" + cors +
                        "Content-Type: application/json\r\nContent-Length: " + bb.Length + "\r\nConnection: close\r\n\r\n");
                    s.Write(hh, 0, hh.Length); s.Write(bb, 0, bb.Length);
                };
                if (method == "OPTIONS") { reply(204, ""); return; }
                if (!Allowed(origin)) { reply(403, "{\"error\":\"not allowed\"}"); return; }
                if (path == "/ping") { reply(200, "{\"app\":\"BR4A Themes\",\"version\":\"" + App.Version + "\"}"); return; }
                if (path == "/focus") { if (OnFocus != null) OnFocus(); reply(200, "{}"); return; }
                // VoiceMeeter Customizer "Open my theme": the list of your own themes, then the files of the one you pick
                string mine = Path.Combine(Setup.Documents(), "Voicemeeter", "themes");
                if (path == "/themes")
                {
                    var items = new List<string>();
                    if (Directory.Exists(mine))
                        foreach (string d in Directory.GetDirectories(mine))
                        {
                            string n = Path.GetFileName(d);
                            if (!File.Exists(Path.Combine(d, "colors.yaml")) || Array.IndexOf(App.Builtin, n.ToLowerInvariant()) >= 0 || !Regex.IsMatch(n, "^[A-Za-z0-9_ .-]{1,64}$")) continue;
                            string pv = Path.Combine(d, "preview.jpg"), pic = File.Exists(pv) && new FileInfo(pv).Length < 400000 ? Convert.ToBase64String(File.ReadAllBytes(pv)) : "";
                            items.Add("{\"name\":\"" + n + "\",\"title\":\"" + App.Title(n).Replace("\"", "") + "\",\"preview\":\"" + pic + "\"}");
                        }
                    reply(200, "{\"themes\":[" + string.Join(",", items) + "]}");
                    return;
                }
                if (path == "/theme")
                {
                    var q = Regex.Match(first[1], "[?&]name=([^&]+)");
                    string n = q.Success ? Uri.UnescapeDataString(q.Groups[1].Value) : "";
                    string d = Path.Combine(mine, n);
                    if (!Regex.IsMatch(n, "^[A-Za-z0-9_ .-]{1,64}$") || n.Contains("..") || !File.Exists(Path.Combine(d, "colors.yaml"))) { reply(404, "{\"error\":\"no such theme\"}"); return; }
                    var parts = new List<string> { "\"colors.yaml\":\"" + Convert.ToBase64String(File.ReadAllBytes(Path.Combine(d, "colors.yaml"))) + "\"" };
                    foreach (string ed in new[] { "potato", "banana" })
                    {
                        string bmp = Path.Combine(d, ed, "bg.bmp");
                        if (File.Exists(bmp)) parts.Add("\"" + ed + "/bg.bmp\":\"" + Convert.ToBase64String(File.ReadAllBytes(bmp)) + "\"");
                    }
                    reply(200, "{\"name\":\"" + n + "\",\"files\":{" + string.Join(",", parts) + "}}");
                    return;
                }
                if (path == "/add" && method == "POST")
                {
                    string cl; int len; if (!h.TryGetValue("Content-Length", out cl) || !int.TryParse(cl, out len) || len <= 0 || len > 80000000) { reply(400, "{\"error\":\"no theme\"}"); return; }
                    byte[] body = new byte[len]; int got = 0; while (got < len) { int r = s.Read(body, got, len - got); if (r <= 0) break; got += r; }
                    var names = OnTheme != null ? OnTheme(body) : new List<string>();
                    reply(names.Count > 0 ? 200 : 400, "{\"added\":[" + string.Join(",", names.Select(x => "\"" + x + "\"")) + "]}");
                    return;
                }
                reply(404, "{}");
            }
            catch (Exception ex) { App.Log(ex); }
        }
    }
}

// ---------- look: soft colours, rounded shapes, glow ----------
static class UI
{
    public static readonly Color Bg = Color.FromArgb(15, 15, 19), Card = Color.FromArgb(27, 27, 33), CardHi = Color.FromArgb(36, 36, 44),
        Line = Color.FromArgb(56, 56, 68), Text = Color.FromArgb(236, 236, 242), Muted = Color.FromArgb(146, 146, 160),
        Red = Color.FromArgb(232, 70, 92), Blue = Color.FromArgb(118, 128, 240), Green = Color.FromArgb(70, 196, 140), Gold = Color.FromArgb(240, 190, 70);

    // --- Appearance: the app's accent (brand) colour, picked by the user. Dark stays; only this colour changes. Red stays fixed for errors/caution. ---
    public static readonly string[] AccentNames = { "Red", "Rose", "Blue", "Violet", "Purple", "Green", "Teal", "Gold", "Orange" };
    public static readonly Color[] AccentColors = {
        Color.FromArgb(232, 70, 92),   Color.FromArgb(240, 90, 150),  Color.FromArgb(96, 124, 246),
        Color.FromArgb(140, 110, 244), Color.FromArgb(176, 92, 232),  Color.FromArgb(64, 198, 138),
        Color.FromArgb(46, 196, 198),  Color.FromArgb(240, 186, 72),  Color.FromArgb(242, 138, 56) };
    public static int AccentIndex;
    public static Color Accent = Color.FromArgb(232, 70, 92);
    static string AccentFile { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceMeeterThemes", "accent.txt"); } }
    public static void SetAccent(int i) { if (i < 0 || i >= AccentColors.Length) i = 0; AccentIndex = i; Accent = AccentColors[i]; }
    public static void LoadAccent() { try { int i; if (File.Exists(AccentFile) && int.TryParse(File.ReadAllText(AccentFile).Trim(), out i)) SetAccent(i); } catch { } }
    public static void SaveAccent() { try { Directory.CreateDirectory(Path.GetDirectoryName(AccentFile)); File.WriteAllText(AccentFile, AccentIndex.ToString()); } catch { } }
    public static Color Mix(Color a, Color b, float t)
    {
        t = Math.Max(0, Math.Min(1, t));
        return Color.FromArgb((int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
    // text flags: no & shortcuts, and right-to-left reading in Arabic
    public static TextFormatFlags Plain { get { return TextFormatFlags.NoPrefix | (L.Ar ? TextFormatFlags.RightToLeft : 0); } }
    public static Color Alpha(Color c, int a) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c); }
    public static GraphicsPath Round(RectangleF r, float rad)
    {
        var p = new GraphicsPath(); float d = rad * 2;
        if (rad <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
    }
    // soft blurred light behind an icon or a selected card
    public static void Glow(Graphics g, RectangleF r, Color c, int strength)
    {
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(r);
            using (var br = new PathGradientBrush(path) { CenterColor = Alpha(c, strength), SurroundColors = new[] { Alpha(c, 0) } }) g.FillPath(br, path);
        }
    }
    public static void Icon(Graphics g, string kind, PointF c, float rad, Color col, float hover)
    {
        Glow(g, new RectangleF(c.X - rad * 2.1f, c.Y - rad * 2.1f, rad * 4.2f, rad * 4.2f), col, (int)(70 + 60 * hover));
        using (var br = new SolidBrush(Alpha(col, (int)(46 + 30 * hover)))) g.FillEllipse(br, c.X - rad, c.Y - rad, rad * 2, rad * 2);
        using (var pen = new Pen(Alpha(col, 170), 1.6f)) g.DrawEllipse(pen, c.X - rad, c.Y - rad, rad * 2, rad * 2);
        Color ink = Mix(col, Color.White, 0.55f); float s = rad * 0.42f;
        using (var pen = new Pen(ink, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            if (kind == "plus") { g.DrawLine(pen, c.X - s, c.Y, c.X + s, c.Y); g.DrawLine(pen, c.X, c.Y - s, c.X, c.Y + s); }
            else if (kind == "down") { g.DrawLine(pen, c.X, c.Y - s, c.X, c.Y + s); g.DrawLine(pen, c.X - s * 0.7f, c.Y + s * 0.3f, c.X, c.Y + s); g.DrawLine(pen, c.X + s * 0.7f, c.Y + s * 0.3f, c.X, c.Y + s); }
            else if (kind == "heart")
            {
                using (var hp = new GraphicsPath())
                {
                    float w = rad * 0.95f, top = c.Y - w * 0.32f;
                    hp.AddBezier(c.X, c.Y + w * 0.5f, c.X - w * 0.95f, c.Y - w * 0.05f, c.X - w * 0.55f, top - w * 0.55f, c.X, top);
                    hp.AddBezier(c.X, top, c.X + w * 0.55f, top - w * 0.55f, c.X + w * 0.95f, c.Y - w * 0.05f, c.X, c.Y + w * 0.5f);
                    using (var br = new SolidBrush(ink)) g.FillPath(br, hp);
                }
            }
        }
    }
}

// a control that animates a 0..1 "hover" value for smooth highlights
class Smooth : Control
{
    protected float hover, hoverTarget; readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 15 };
    public Smooth()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.Selectable, false); Cursor = Cursors.Hand;
        anim.Tick += (s, e) => { hover += (hoverTarget - hover) * 0.22f; if (Math.Abs(hoverTarget - hover) < 0.01f) { hover = hoverTarget; anim.Stop(); } Invalidate(); };
    }
    protected void Kick() { if (!anim.Enabled) anim.Start(); }
    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hoverTarget = 1; Kick(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hoverTarget = 0; Kick(); }
    protected override void OnMouseWheel(MouseEventArgs e)   // pass the wheel to the list so it scrolls smoothly
    {
        var f = Parent as SmoothFlow; if (f != null) f.Wheel(e.Delta); else base.OnMouseWheel(e);
    }
    protected override void Dispose(bool d) { if (d) anim.Dispose(); base.Dispose(d); }
}

class RoundButton : Smooth
{
    public override string Text { get { return base.Text; } set { base.Text = L.T(value); } }
    public Color Fill = UI.Accent, Ink = Color.White, Border = Color.Empty; public float Radius = 10; public string Sub;
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent != null ? Parent.BackColor : UI.Bg);
        var r = new RectangleF(1, 1, Width - 3, Height - 3); float k = Enabled ? hover : 0;
        Color fill = Enabled ? UI.Mix(Fill, Fill == UI.Bg || Fill.A == 0 ? UI.CardHi : Color.White, Fill == UI.Bg ? k : k * 0.12f) : UI.Mix(Fill, UI.Bg, 0.55f);
        if (Fill.A > 0 && Fill != UI.Bg && Enabled) UI.Glow(g, new RectangleF(-10, -6, Width + 20, Height + 12), Fill, (int)(18 + 30 * k));
        using (var p = UI.Round(r, Radius))
        {
            using (var br = new SolidBrush(fill)) g.FillPath(br, p);
            if (Border != Color.Empty) using (var pen = new Pen(Enabled ? UI.Mix(Border, Color.White, k * 0.25f) : UI.Line, 1.5f)) g.DrawPath(pen, p);
        }
        Color ink = Enabled ? Ink : UI.Mix(Ink, UI.Bg, 0.5f);
        if (string.IsNullOrEmpty(Sub))
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | UI.Plain);
        else
        {   // title + a small line under it
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 3, Width, Height / 2), ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | UI.Plain);
            using (var f = new Font("Segoe UI", 8.5f))
                TextRenderer.DrawText(g, L.T(Sub), f, new Rectangle(0, Height / 2 + 1, Width, Height / 2 - 3), UI.Mix(Border == Color.Empty ? Ink : Border, Color.White, 0.35f + 0.3f * k),
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | UI.Plain);
        }
    }
}

// "by br4a" (GitHub) and the Discord name next to the app title
class LinkChip : Smooth
{
    public string Kind, Label; string flash; readonly System.Windows.Forms.Timer back = new System.Windows.Forms.Timer { Interval = 1400 };
    public LinkChip() { back.Tick += (s, e) => { back.Stop(); flash = null; Invalidate(); }; }
    public void Flash(string text) { flash = text; back.Stop(); back.Start(); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Height / 2f))
        using (var br = new SolidBrush(UI.Mix(UI.Card, UI.CardHi, hover))) g.FillPath(br, p);
        float cx = Height / 2f + 2, cy = Height / 2f, r = Height / 2f - 5;
        Color tint = Kind == "discord" ? Color.FromArgb(88, 101, 242) : UI.Text;
        if (Kind == "discord")
        {
            using (var br = new SolidBrush(tint)) g.FillEllipse(br, cx - r, cy - r, r * 2, r * 2);
            using (var face = UI.Round(new RectangleF(cx - r * 0.62f, cy - r * 0.42f, r * 1.24f, r * 0.9f), r * 0.38f))
            using (var br = new SolidBrush(Color.White)) g.FillPath(br, face);
            using (var br = new SolidBrush(tint)) { g.FillEllipse(br, cx - r * 0.36f, cy - r * 0.12f, r * 0.24f, r * 0.3f); g.FillEllipse(br, cx + r * 0.12f, cy - r * 0.12f, r * 0.24f, r * 0.3f); }
        }
        else if (Kind == "language")   // a globe
        {
            using (var pen = new Pen(UI.Mix(UI.Muted, UI.Text, hover), 1.4f))
            {
                g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2); g.DrawEllipse(pen, cx - r * 0.45f, cy - r, r * 0.9f, r * 2);
                g.DrawLine(pen, cx - r, cy, cx + r, cy);
            }
        }
        else if (Kind == "issue")   // a speech bubble with three dots
        {
            Color ic = UI.Mix(UI.Muted, UI.Text, hover);
            using (var pen = new Pen(ic, 1.5f))
            using (var bub = UI.Round(new RectangleF(cx - r, cy - r * 0.78f, r * 2, r * 1.42f), r * 0.45f))
                g.DrawPath(pen, bub);
            using (var br = new SolidBrush(ic))
                for (int k = -1; k <= 1; k++) g.FillEllipse(br, cx + k * (r * 0.5f) - 1.1f, cy - r * 0.1f - 1.1f, 2.2f, 2.2f);
        }
        else if (Kind == "palette")   // a filled dot in the current accent colour
        {
            using (var br = new SolidBrush(UI.Accent)) g.FillEllipse(br, cx - r, cy - r, r * 2, r * 2);
            using (var pen = new Pen(UI.Mix(UI.Accent, Color.White, 0.35f + hover * 0.25f), 1.4f)) g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
        }
        else
        {
            using (var pen = new Pen(UI.Mix(UI.Muted, UI.Text, hover), 1.6f)) g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            using (var f = new Font("Segoe UI Semibold", 7.5f)) TextRenderer.DrawText(g, "</>", f, new Rectangle((int)(cx - r), (int)(cy - r), (int)(r * 2), (int)(r * 2)), UI.Mix(UI.Muted, UI.Text, hover), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | UI.Plain);
        }
        TextRenderer.DrawText(g, flash ?? Label, Font, new Rectangle((int)(cx + r + 6), 0, Width, Height), flash != null ? UI.Green : UI.Mix(UI.Muted, UI.Text, hover),
                              TextFormatFlags.VerticalCenter | UI.Plain);
    }
    protected override void Dispose(bool d) { if (d) back.Dispose(); base.Dispose(d); }
}

// Appearance: a small popup to pick the app's accent colour, opened from the palette chip in the header
class AccentPicker : Form
{
    readonly Action<int> pick;
    const int Cell = 44, Pad = 14, TitleH = 30, Cols = 5, Dot = 15;
    int hot = -1; readonly Rectangle[] cells;
    public AccentPicker(Action<int> onPick)
    {
        pick = onPick;
        FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual; ShowInTaskbar = false;
        BackColor = UI.Card; DoubleBuffered = true; KeyPreview = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        int n = UI.AccentColors.Length, rows = (n + Cols - 1) / Cols;
        ClientSize = new Size(Pad * 2 + Cols * Cell, Pad + TitleH + rows * Cell + Pad);
        cells = new Rectangle[n];
        for (int i = 0; i < n; i++) cells[i] = new Rectangle(Pad + (i % Cols) * Cell, Pad + TitleH + (i / Cols) * Cell, Cell, Cell);
    }
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ClassStyle |= 0x20000; return cp; } }   // CS_DROPSHADOW
    protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); Close(); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); base.OnKeyDown(e); }
    int HitTest(Point p)
    {
        for (int i = 0; i < cells.Length; i++)
        { float dx = p.X - (cells[i].X + Cell / 2f), dy = p.Y - (cells[i].Y + Cell / 2f); if (dx * dx + dy * dy <= (Dot + 3) * (Dot + 3)) return i; }
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) { int h = HitTest(e.Location); if (h != hot) { hot = h; Cursor = h >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); } base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { if (hot != -1) { hot = -1; Invalidate(); } base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { int h = HitTest(e.Location); if (h >= 0) { var p = pick; Close(); if (p != null) p(h); } base.OnMouseDown(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(UI.Card);
        using (var pen = new Pen(UI.Line, 1f)) g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        using (var f = new Font("Segoe UI Semibold", 10f))
            TextRenderer.DrawText(g, L.T("App colour"), f, new Rectangle(Pad, 8, Width - Pad * 2, TitleH - 6), UI.Text, TextFormatFlags.VerticalCenter | UI.Plain);
        for (int i = 0; i < UI.AccentColors.Length; i++)
        {
            var c = cells[i]; float cx = c.X + Cell / 2f, cy = c.Y + Cell / 2f;
            if (i == hot) using (var br = new SolidBrush(UI.CardHi)) using (var p = UI.Round(new RectangleF(c.X + 2, c.Y + 2, Cell - 4, Cell - 4), 9)) g.FillPath(br, p);
            using (var br = new SolidBrush(UI.AccentColors[i])) g.FillEllipse(br, cx - Dot, cy - Dot, Dot * 2, Dot * 2);
            if (i == UI.AccentIndex) using (var pen = new Pen(Color.White, 2.2f)) g.DrawEllipse(pen, cx - Dot - 3, cy - Dot - 3, (Dot + 3) * 2, (Dot + 3) * 2);
        }
    }
}

// scrolling ticker in the Community header next to the language button
class MarqueeBanner : Control
{
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 };
    const float Gap = 46f;    // space between the end of the text and where it starts again
    const float Speed = 1.2f;
    float scrollX;
    float textW;
    bool measured;
    string currentText = "";

    public MarqueeBanner()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Font = new Font("Segoe UI Semibold", 8.5f);
        timer.Tick += (s, e) => { if (Visible && Width > 0) { Step(); Invalidate(); } };
    }

    public void SetNotice(string text, bool active)
    {
        string next = text ?? "";
        if (currentText != next) { currentText = next; measured = false; scrollX = 0; }
        Visible = active && currentText.Length > 0 && Width > 24;
        if (Visible) { if (!timer.Enabled) timer.Start(); Invalidate(); }
        else if (timer.Enabled) timer.Stop();
    }

    StringFormat Format()
    {
        var sf = new StringFormat(StringFormat.GenericTypographic);
        sf.FormatFlags |= StringFormatFlags.NoWrap;
        sf.Trimming = StringTrimming.None;
        sf.LineAlignment = StringAlignment.Center;
        sf.Alignment = StringAlignment.Near;
        if (L.Ar) sf.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
        return sf;
    }

    void Step()
    {
        float unit = textW + Gap;
        if (unit <= Gap) return;   // not measured yet
        if (L.Ar) { scrollX += Speed; if (scrollX >= unit) scrollX -= unit; }
        else      { scrollX -= Speed; if (scrollX <= -unit) scrollX += unit; }
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible && currentText.Length > 0) { if (!timer.Enabled) timer.Start(); }
        else if (timer.Enabled) timer.Stop();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent != null ? Parent.BackColor : UI.Bg);
        if (Width < 16 || Height < 12 || string.IsNullOrEmpty(currentText)) return;

        Color band = UI.Mix(UI.Card, UI.Gold, 0.12f);   // one flat tone so the fades match it exactly
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var path = UI.Round(rect, Height / 2f))
        using (var sf = Format())
        {
            using (var br = new SolidBrush(band)) g.FillPath(br, path);

            if (!measured) { textW = g.MeasureString(currentText, Font, PointF.Empty, sf).Width; measured = true; }
            float unit = textW + Gap;

            var saved = g.Save();
            g.SetClip(path);                              // keep everything inside the rounded shape
            using (var ink = new SolidBrush(UI.Mix(UI.Gold, Color.White, 0.22f)))
            {
                float baseX = scrollX % unit; if (baseX > 0) baseX -= unit;
                for (float x = baseX; x < Width; x += unit)
                    g.DrawString(currentText, Font, ink, new RectangleF(x, 0, textW + 4f, Height), sf);
            }
            // soft fade at both ends: the text melts into the band instead of being cut off
            float fw = Height * 1.25f;
            using (var lb = new LinearGradientBrush(new RectangleF(-1, 0, fw + 1, Height), band, Color.FromArgb(0, band), LinearGradientMode.Horizontal))
                g.FillRectangle(lb, 0, 0, fw, Height);
            using (var rb = new LinearGradientBrush(new RectangleF(Width - fw, 0, fw + 1, Height), Color.FromArgb(0, band), band, LinearGradientMode.Horizontal))
                g.FillRectangle(rb, Width - fw, 0, fw, Height);
            g.Restore(saved);

            using (var pen = new Pen(UI.Alpha(UI.Gold, 165), 1.3f)) g.DrawPath(pen, path);   // crisp gold edge on top
        }
    }

    protected override void Dispose(bool d)
    {
        if (d) timer.Dispose();
        base.Dispose(d);
    }
}

// custom dark disclaimer dialog matching the app theme before uploading a community theme
class ShareDisclaimerDialog : Form
{
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);

    public ShareDisclaimerDialog(string themeTitle)
    {
        bool ar = L.Ar;
        Text = ar ? "تنويه وإخلاء مسؤولية" : "Notice & Disclaimer";
        BackColor = UI.Bg;
        ForeColor = UI.Text;
        Font = new Font("Segoe UI", 10f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(510, 260);
        RightToLeft = ar ? RightToLeft.Yes : RightToLeft.No;
        RightToLeftLayout = false;

        var card = new Panel
        {
            Location = new Point(14, 14),
            Size = new Size(482, 174),
            BackColor = UI.Card
        };
        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(UI.Bg);
            using (var p = UI.Round(new RectangleF(0.5f, 0.5f, card.Width - 1.5f, card.Height - 1.5f), 12))
            {
                using (var br = new SolidBrush(UI.Card)) g.FillPath(br, p);
                using (var pen = new Pen(UI.Alpha(UI.Gold, 140), 1.1f)) g.DrawPath(pen, p);
            }
        };

        string bodyText = ar
            ? "اتقِ الله فيما ترفع ♥ أنت وحدك المسؤول عن كل ما تشاركه هنا، وأي محتوى محرّم أو مخل أو مؤذي إثمه على صاحبه، وأنا أبرأ إلى الله منه. ولي الحق في حذف أي عمل مخالف."
            : "Please be mindful of what you share ♥ You alone are responsible for anything you upload, and any prohibited, explicit, or harmful content is the uploader's own responsibility. I take no responsibility for it and reserve the right to remove any violating theme.";

        var heading = new TLabel
        {
            Text = ar ? ("مشاركة الثيم: " + themeTitle) : ("Sharing theme: " + themeTitle),
            Location = new Point(16, 14),
            Size = new Size(450, 24),
            ForeColor = UI.Gold,
            BackColor = UI.Card,
            Font = new Font("Segoe UI Semibold", 10.5f)
        };

        var message = new TLabel
        {
            Text = bodyText,
            Location = new Point(16, 44),
            Size = new Size(450, 116),
            ForeColor = UI.Text,
            BackColor = UI.Card,
            Font = new Font("Segoe UI", 9.8f)
        };

        card.Controls.AddRange(new Control[] { heading, message });

        var btnCancel = new RoundButton
        {
            Text = ar ? "إلغاء" : "Cancel",
            Location = new Point(256, 202),
            Size = new Size(114, 40),
            Fill = UI.Bg,
            Border = UI.Line,
            Ink = UI.Text,
            Font = new Font("Segoe UI Semibold", 9.8f)
        };
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        var btnAgree = new RoundButton
        {
            Text = ar ? "موافق" : "Agree",
            Location = new Point(382, 202),
            Size = new Size(114, 40),
            Fill = UI.Accent,
            Ink = Color.White,
            Font = new Font("Segoe UI Semibold", 9.8f)
        };
        btnAgree.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

        Controls.AddRange(new Control[] { card, btnCancel, btnAgree });
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            int on = 1;
            DwmSetWindowAttribute(Handle, 20, ref on, 4);
            int cap = UI.Bg.R | (UI.Bg.G << 8) | (UI.Bg.B << 16);
            DwmSetWindowAttribute(Handle, 35, ref cap, 4);
            int border = UI.Line.R | (UI.Line.G << 8) | (UI.Line.B << 16);
            DwmSetWindowAttribute(Handle, 34, ref border, 4);
        }
        catch { }
    }
}

// red caution box: this is not an official VB-Audio product
class Caution : Control
{
    public Caution() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 7))
        {
            using (var br = new SolidBrush(UI.Alpha(UI.Red, 34))) g.FillPath(br, p);
            using (var pen = new Pen(UI.Alpha(UI.Red, 170), 1.2f)) g.DrawPath(pen, p);
        }
        float cx = 15, cy = Height / 2f;   // warning triangle
        using (var tri = new GraphicsPath())
        {
            tri.AddPolygon(new[] { new PointF(cx, cy - 7), new PointF(cx + 7.5f, cy + 6), new PointF(cx - 7.5f, cy + 6) });
            using (var br = new SolidBrush(UI.Red)) g.FillPath(br, tri);
        }
        using (var pen = new Pen(Color.White, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, cx, cy - 2.5f, cx, cy + 1.5f);
        using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, cx - 0.9f, cy + 3f, 1.8f, 1.8f);
        TextRenderer.DrawText(g, L.T(Text), Font, new Rectangle(30, 0, Width - 34, Height), Color.FromArgb(255, 170, 180), TextFormatFlags.VerticalCenter | UI.Plain);
    }
}

// two tabs with a highlight that slides between them
class Tabs : Smooth
{
    public string[] Items = { "Ready themes", "My themes", "Community", "VoiceMeeter Settings" }; public int Selected; public event Action<int> Changed;
    float pos; readonly System.Windows.Forms.Timer slide = new System.Windows.Forms.Timer { Interval = 15 };
    public Tabs() { slide.Tick += (s, e) => { pos += (Selected - pos) * 0.25f; if (Math.Abs(Selected - pos) < 0.005f) { pos = Selected; slide.Stop(); } Invalidate(); }; }
    public void Select(int i, bool animate) { Selected = i; if (animate) slide.Start(); else { pos = i; Invalidate(); } }
    protected override void OnMouseClick(MouseEventArgs e)
    {
        int i = Math.Min(Items.Length - 1, e.X * Items.Length / Math.Max(1, Width)); if (i != Selected) { Select(i, true); if (Changed != null) Changed(i); }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 10)) using (var br = new SolidBrush(UI.Card)) g.FillPath(br, p);
        float w = (Width - 8) / (float)Items.Length; var hl = new RectangleF(4 + pos * w, 4, w, Height - 9);
        using (var p = UI.Round(hl, 8)) { using (var br = new SolidBrush(UI.CardHi)) g.FillPath(br, p); using (var pen = new Pen(UI.Alpha(UI.Accent, 150), 1.2f)) g.DrawPath(pen, p); }
        for (int i = 0; i < Items.Length; i++)
            TextRenderer.DrawText(g, L.T(Items[i]), Font, new Rectangle((int)(4 + i * w), 0, (int)w, Height), UI.Mix(UI.Muted, UI.Text, 1 - Math.Abs(pos - i)),
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | UI.Plain);
    }
    protected override void Dispose(bool d) { if (d) slide.Dispose(); base.Dispose(d); }
}

// a theme card (picture + name) or an action card (icon + title + text)
class Tile : Smooth
{
    public string Key, Title, Note, IconKind; public Image Pic; public Color Tint = UI.Accent; public bool Action, Selected;
    float sel; readonly System.Windows.Forms.Timer selAnim = new System.Windows.Forms.Timer { Interval = 15 };
    public Tile()
    {
        Size = new Size(300, 216); Margin = new Padding(8);
        selAnim.Tick += (s, e) => { float t = Selected ? 1 : 0; sel += (t - sel) * 0.25f; if (Math.Abs(t - sel) < 0.01f) { sel = t; selAnim.Stop(); } Invalidate(); };
    }
    public void SetSelected(bool v) { if (v != Selected) { Selected = v; selAnim.Start(); } }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.Clear(Parent != null ? Parent.BackColor : UI.Bg);
        var r = new RectangleF(5, 5, Width - 11, Height - 11);
        if (sel > 0) UI.Glow(g, new RectangleF(-30, -24, Width + 60, Height + 48), UI.Accent, (int)(55 * sel));
        using (var p = UI.Round(r, 12))
        {
            using (var br = new SolidBrush(UI.Mix(UI.Card, UI.CardHi, Math.Max(hover, sel)))) g.FillPath(br, p);
            if (Action)
            {
                using (var pen = new Pen(UI.Mix(UI.Line, UI.Alpha(Tint, 200), hover * 0.7f), 1.4f) { DashStyle = DashStyle.Dash }) g.DrawPath(pen, p);
                UI.Icon(g, IconKind, new PointF(Width / 2f, 74), 26, Tint, hover);
                using (var f = new Font("Segoe UI Semibold", 12.5f)) TextRenderer.DrawText(g, L.T(Title), f, new Rectangle(0, 116, Width, 28), UI.Text, TextFormatFlags.HorizontalCenter | UI.Plain);
                using (var f = new Font("Segoe UI", 9.5f)) TextRenderer.DrawText(g, L.T(Note), f, new Rectangle(18, 146, Width - 36, 44), UI.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | UI.Plain);
            }
            else
            {
                if (Pic != null)
                {
                    var ir = new RectangleF(r.X + 4, r.Y + 4, r.Width - 8, 172);
                    var st = g.Save();
                    using (var ip = UI.Round(ir, 9)) g.SetClip(ip);
                    g.DrawImage(Pic, ir); g.Restore(st);
                }
                int titleW = Width - 28;   // leave room for the "on now" badge so a long name never runs under it or off the card
                if (!string.IsNullOrEmpty(Note)) using (var nf = new Font("Segoe UI Semibold", 8.5f)) titleW = Width - 30 - TextRenderer.MeasureText(L.T(Note), nf).Width - 22;
                using (var f = new Font("Segoe UI Semibold", 11f)) TextRenderer.DrawText(g, Title, f, new Rectangle(14, 184, Math.Max(24, titleW), 24), UI.Text, TextFormatFlags.EndEllipsis | UI.Plain);
                if (!string.IsNullOrEmpty(Note))
                {
                    using (var f = new Font("Segoe UI Semibold", 8.5f))
                    {
                        string note = L.T(Note); var sz = TextRenderer.MeasureText(note, f); var nr = new RectangleF(Width - sz.Width - 30, 186, sz.Width + 14, 20);
                        using (var np = UI.Round(nr, 10)) using (var br = new SolidBrush(UI.Alpha(UI.Green, 50))) g.FillPath(br, np);
                        TextRenderer.DrawText(g, note, f, Rectangle.Round(nr), UI.Mix(UI.Green, Color.White, 0.35f), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | UI.Plain);
                    }
                }
                using (var pen = new Pen(UI.Mix(UI.Alpha(UI.Line, 0), UI.Accent, sel), 2f)) g.DrawPath(pen, p);
            }
        }
    }
    protected override void Dispose(bool d) { if (d) { selAnim.Dispose(); if (Pic != null) Pic.Dispose(); } base.Dispose(d); }
}

// the card list: smooth wheel scrolling, no flicker, dark scrollbar
class SmoothFlow : FlowLayoutPanel
{
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);
    float y, target; readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 12 };
    public SmoothFlow()
    {
        DoubleBuffered = true; AutoScroll = true;
        anim.Tick += (s, e) =>
        {
            y += (target - y) * 0.2f; if (Math.Abs(target - y) < 0.5f) { y = target; anim.Stop(); }
            AutoScrollPosition = new Point(0, (int)y);
        };
        Scroll += (s, e) => { y = target = -AutoScrollPosition.Y; };
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); try { SetWindowTheme(Handle, "DarkMode_Explorer", null); } catch { } }
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }   // WS_EX_COMPOSITED: no flicker
    public void Wheel(int delta)
    {
        int max = Math.Max(0, DisplayRectangle.Height - ClientSize.Height);
        if (!anim.Enabled) y = -AutoScrollPosition.Y;
        target = Math.Max(0, Math.Min(max, target - delta * 0.9f)); anim.Start();
    }
    public void Reset() { anim.Stop(); y = target = 0; AutoScrollPosition = new Point(0, 0); }
    // glide to a card (never jump on focus changes)
    public void ShowCard(Control c)
    {
        int top = c.Top - AutoScrollPosition.Y, max = Math.Max(0, DisplayRectangle.Height - ClientSize.Height), cur = -AutoScrollPosition.Y;
        if (top - 8 >= cur && top + c.Height + 8 <= cur + ClientSize.Height) return;
        if (!anim.Enabled) y = cur;
        target = Math.Max(0, Math.Min(max, top - 8)); anim.Start();
    }
    protected override Point ScrollToControl(Control activeControl) { return DisplayRectangle.Location; }
    protected override void OnMouseWheel(MouseEventArgs e) { Wheel(e.Delta); }
    protected override void Dispose(bool d) { if (d) anim.Dispose(); base.Dispose(d); }
}

class ThemeInfo
{
    public string Name, Dir; public bool Mine;
}

partial class MainForm : Form
{
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);

    // ---------- paths ----------
    readonly string root = AppDomain.CurrentDomain.BaseDirectory;
    string Engine { get { return Path.Combine(root, "installer", "VoicemeeterThemes.ps1"); } }
    string PackThemes { get { return Path.Combine(root, "themes"); } }
    string Thumbs { get { return Path.Combine(root, "installer", "thumbs"); } }
    // the exe was started alone (or from inside the zip): the engine or the ready themes are not next to it
    bool Broken() { return !File.Exists(Engine) || !App.Builtin.Any(n => Directory.Exists(Path.Combine(PackThemes, n))); }
    void RepairNow()
    {
        ShowNews("Some files are missing. Getting them for you...", "", App.RepoUrl + "/releases/latest", null, Color.FromArgb(52, 44, 16), UI.Gold);
        dlLabel = "Downloading the ready themes... ";
        updateZip = App.RepoUrl + "/releases/latest/download/VoiceMeeterThemes.zip"; StartUpdate();
    }
    string dlLabel = "Downloading the update... ";
    readonly string docs = Setup.Documents();
    string VmDocs { get { return Path.Combine(docs, "Voicemeeter"); } }
    string MyThemes { get { return Path.Combine(VmDocs, "themes"); } }
    string Settings { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceMeeterThemes"); } }

    readonly Label sub, status, newsText;
    readonly Tabs tabs;
    readonly RoundButton btnApply, btnRestore, btnShare, newsBtn, newsClose;
    readonly SmoothFlow flow;
    readonly Panel bar, fill, news;
    readonly MarqueeBanner communityMarquee;
    readonly Dictionary<string, Tile> cards = new Dictionary<string, Tile>();
    List<ThemeInfo> catalog = new List<ThemeInfo>();
    bool showMine, onCommunity; string selected, current, vmDir, newsLink, newsId, updateZip;
    public bool Again;
    void Ui(Action a) { try { BeginInvoke(a); } catch (InvalidOperationException) { } }   // the window may be closed already
    void SwitchLanguage()
    {
        if (bar.Visible || vmBusy || communityLoading && !onCommunity || !newsBtn.Enabled) return;   // wait until the running work is done
        App.StartTab = tabs.Selected; App.StartAt = Location; L.Set(!L.Ar); Again = true; Close();
    }
    // Appearance: open the colour picker; choosing one saves it and rebuilds the window with the new accent everywhere
    void OpenAppearance()
    {
        if (bar.Visible || vmBusy) return;
        var picker = new AccentPicker(i =>
        {
            if (i == UI.AccentIndex) return;
            UI.SetAccent(i); UI.SaveAccent();
            App.StartTab = tabs.Selected; App.StartAt = Location; Again = true; Close();
        });
        var pt = appearanceChip.PointToScreen(new Point(0, appearanceChip.Height + 6));
        var scr = Screen.FromControl(this).WorkingArea;
        pt.X = Math.Min(pt.X, scr.Right - picker.Width - 8); pt.Y = Math.Min(pt.Y, scr.Bottom - picker.Height - 8);
        picker.Location = pt; picker.Show(this);
    }
    Caution caution; LinkChip discordChip, githubChip, languageChip, feedbackChip, appearanceChip; Label head; readonly ToolTip tips = new ToolTip();
    // title + the chips after it, sized to their text; places the scrolling marquee beside the language button when active
    void LayoutHeader()
    {
        bool newsOn = news != null && news.Visible;
        int x = 22 + head.PreferredWidth + 14;
        foreach (var chip in new[] { githubChip, discordChip, languageChip, feedbackChip, appearanceChip })
        {
            if (chip == null) continue;
            if ((chip == feedbackChip || chip == appearanceChip) && newsOn) { chip.Visible = false; continue; }   // the news banner needs the room
            chip.Visible = true;
            chip.Width = chip.Height + 14 + TextRenderer.MeasureText(chip.Label, chip.Font).Width; chip.Left = x; x += chip.Width + 8; chip.Invalidate();
        }
        if (communityMarquee != null)
        {
            int rightLimit = (news != null && news.Visible) ? news.Left - 10 : ClientSize.Width - 20;
            int leftPos = x + 4;
            int w = rightLimit - leftPos;
            bool active = onCommunity && w >= 48;
            if (active)
            {
                communityMarquee.Location = new Point(leftPos, 19);
                communityMarquee.Size = new Size(w, 26);
            }
            string marqueeText = L.Ar
                ? "اتقِ الله فيما ترفع ♥ أنت وحدك المسؤول عن كل ما تشاركه هنا، وأي محتوى محرّم أو مخل أو مؤذي إثمه على صاحبه، وأنا أبرأ إلى الله منه. ولي الحق في حذف أي عمل مخالف."
                : "Please be mindful of what you share ♥ You alone are responsible for anything you upload, and any prohibited, explicit, or harmful content is the uploader's own responsibility. I take no responsibility for it and reserve the right to remove any violating theme.";
            communityMarquee.SetNotice(marqueeText, active);
        }
    }

    public MainForm()
    {
        Text = "BR4A Themes"; BackColor = UI.Bg; ForeColor = UI.Text; DoubleBuffered = true;
        if (App.StartAt != null) { StartPosition = FormStartPosition.Manual; Location = App.StartAt.Value; } else StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
        ClientSize = new Size(1010, 704); Font = new Font("Segoe UI", 10f); Opacity = 0;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        AllowDrop = true; DragEnter += OnDragEnter; DragDrop += OnDragDrop;

        head = new TLabel { Text = "Themes", Font = new Font("Segoe UI Semibold", 17f), Location = new Point(22, 12), AutoSize = true, ForeColor = UI.Text };
        Controls.Add(head);
        var gh = new LinkChip { Kind = "github", Label = "Developed by Alzahrani", Location = new Point(140, 19), Size = new Size(190, 26), Font = new Font("Segoe UI Semibold", 9.5f) };
        gh.Click += (s, e) => App.Open(App.GithubUrl);
        var dc = new LinkChip { Kind = "discord", Label = "eightevils", Location = new Point(340, 19), Size = new Size(118, 26), Font = new Font("Segoe UI Semibold", 9.5f) };
        dc.Click += (s, e) => { try { Clipboard.SetText(App.Discord); dc.Flash("Copied!"); } catch { } };
        tips.SetToolTip(gh, App.GithubUrl.Replace("https://", "")); tips.SetToolTip(dc, L.T("Discord: " + App.Discord + " (click to copy)"));
        discordChip = dc; githubChip = gh;
        languageChip = new LinkChip { Kind = "language", Label = L.Ar ? "English" : "\u0627\u0644\u0639\u0631\u0628\u064A\u0629", Location = new Point(460, 19), Size = new Size(90, 26), Font = new Font("Segoe UI Semibold", 9.5f) };
        languageChip.Click += (s, e) => SwitchLanguage(); tips.SetToolTip(languageChip, L.Ar ? "Switch to English" : "\u0627\u0644\u062A\u062D\u0648\u064A\u0644 \u0625\u0644\u0649 \u0627\u0644\u0639\u0631\u0628\u064A\u0629");
        feedbackChip = new LinkChip { Kind = "issue", Label = L.Ar ? "\u062A\u0648\u0627\u0635\u0644" : "Contact", Location = new Point(556, 19), Size = new Size(100, 26), Font = new Font("Segoe UI Semibold", 9.5f) };
        feedbackChip.Click += (s, e) => App.Open(App.IssuesUrl);
        tips.SetToolTip(feedbackChip, L.Ar ? "\u0639\u0646\u062F\u0643 \u0645\u0644\u0627\u062D\u0638\u0629 \u0623\u0648 \u0627\u0642\u062A\u0631\u0627\u062D \u0623\u0648 \u062A\u0628\u064A \u062A\u062A\u0648\u0627\u0635\u0644\u061F \u0627\u0641\u062A\u062D issue \u0641\u064A GitHub" : "Feedback, a suggestion, or want to reach out? Open a GitHub issue");
        appearanceChip = new LinkChip { Kind = "palette", Label = "", Location = new Point(680, 19), Size = new Size(30, 26) };
        appearanceChip.Click += (s, e) => OpenAppearance();
        tips.SetToolTip(appearanceChip, L.Ar ? "\u0644\u0648\u0646 \u0627\u0644\u0628\u0631\u0646\u0627\u0645\u062C" : "App colour");
        communityMarquee = new MarqueeBanner { Visible = false };
        Controls.AddRange(new Control[] { gh, dc, languageChip, feedbackChip, appearanceChip, communityMarquee });
        tabs = new Tabs { Location = new Point(24, 56), Size = new Size(608, 34), Font = new Font("Segoe UI Semibold", 10f) };
        tabs.Changed += i => { if (i == 3) ShowSettings(); else if (i == 2) ShowCommunity(); else ShowTab(i == 1); }; Controls.Add(tabs);
        sub = new TLabel { ForeColor = UI.Muted, AutoSize = true, Location = new Point(648, 64), Font = new Font("Segoe UI", 9.5f) };
        Controls.Add(sub);

        flow = new SmoothFlow { Location = new Point(14, 100), Size = new Size(986, 500), BackColor = UI.Bg, AllowDrop = true };
        flow.DragEnter += OnDragEnter; flow.DragDrop += OnDragDrop;
        Controls.Add(flow);

        // news / update banner (top right)
        news = new Panel { Location = new Point(556, 10), Size = new Size(440, 40), BackColor = Color.FromArgb(26, 30, 58), Visible = false };
        newsText = new TLabel { Location = new Point(12, 4), Size = new Size(276, 32), ForeColor = UI.Text, Font = new Font("Segoe UI Semibold", 9f), TextAlign = L.Ar ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft, UseMnemonic = false };
        newsBtn = new RoundButton { Text = "Open", Location = new Point(294, 5), Size = new Size(104, 30), Fill = UI.Blue, Font = new Font("Segoe UI Semibold", 9f), Radius = 8 };
        newsClose = new RoundButton { Text = "\u2715", Location = new Point(404, 5), Size = new Size(30, 30), Fill = Color.FromArgb(40, 44, 80), Font = new Font("Segoe UI", 8.5f), Radius = 8 };
        newsBtn.Click += (s, e) => { if (updateZip != null) StartUpdate(); else if (newsLink != null) App.Open(newsLink); };
        newsClose.Click += (s, e) => { news.Visible = false; if (newsId != null) Remember(newsId); LayoutHeader(); };
        news.Controls.AddRange(new Control[] { newsText, newsBtn, newsClose }); Controls.Add(news); news.BringToFront();

        bar = new Panel { Location = new Point(24, 608), Size = new Size(968, 4), BackColor = Color.FromArgb(38, 38, 46), Visible = false };
        fill = new Panel { Location = new Point(0, 0), Size = new Size(0, 4), BackColor = UI.Accent }; bar.Controls.Add(fill); Controls.Add(bar);
        status = new TLabel { Location = new Point(24, 620), Size = new Size(330, 44), ForeColor = UI.Muted, Font = new Font("Segoe UI", 9.5f), UseMnemonic = false,
                             Text = "Voicemeeter restarts for a few seconds when you apply a theme." };
        Controls.Add(status);
        Controls.Add(caution = new Caution { Text = "Unofficial tool by br4a. Not made by or affiliated with VB-Audio.", Location = new Point(24, 670), Size = new Size(470, 26), Font = new Font("Segoe UI Semibold", 8.5f) });

        btnShare = new RoundButton { Text = "Share my theme", Sub = "Let everyone use your design ✨", Location = new Point(362, 620), Size = new Size(220, 44), Fill = UI.Bg, Border = UI.Blue, Font = new Font("Segoe UI Semibold", 10f), Visible = false };
        btnShare.Click += (s, e) => Share(selected);
        btnRestore = new RoundButton { Text = "Uninstall", Location = new Point(594, 620), Size = new Size(220, 44), Fill = UI.Bg, Border = UI.Line, Ink = Color.FromArgb(200, 200, 208) };
        btnRestore.Click += (s, e) => Uninstall();
        btnApply = new RoundButton { Text = "Pick a theme", Location = new Point(826, 620), Size = new Size(166, 44), Fill = UI.Accent, Font = new Font("Segoe UI Semibold", 10.5f), Enabled = false };
        btnApply.Click += (s, e) => Apply();
        Controls.AddRange(new Control[] { btnShare, btnRestore, btnApply });
        BuildSettings();
        LayoutHeader();

        try { if (File.Exists(ConfigCache)) ApplyConfig(new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(ConfigCache))); } catch { }
        vmDir = FindVoicemeeter();
        string[] eds = Editions(vmDir);
        sub.Text = eds.Length > 0 ? "Found: Voicemeeter " + string.Join(" + ", eds)
                                  : "Voicemeeter was not found. Install it first (vb-audio.com).";
        if (eds.Length == 0) sub.ForeColor = UI.Red;
        btnRestore.Enabled = File.Exists(Path.Combine(VmDocs, "voicemeeter-themes.txt")) || HasThemedCopy();
        if (IsOutdated()) { status.ForeColor = UI.Gold; status.Text = "Voicemeeter was updated. Press Apply once to update your theme."; }

        current = CurrentTheme();
        LoadCatalog();
        // start on "My themes" when this package brings your own theme (VoiceMeeter Customizer download) or yours is on
        ThemeInfo packMine = catalog.FirstOrDefault(t => t.Mine && t.Dir.StartsWith(PackThemes, StringComparison.OrdinalIgnoreCase));
        ThemeInfo cur = catalog.FirstOrDefault(t => t.Name == current);
        ThemeInfo asked = App.SelectOnStart == null ? null : catalog.FirstOrDefault(t => t.Name == App.SelectOnStart);
        if (asked != null) { ShowTab(asked.Mine); Pick(asked.Name); }
        else if (packMine != null) { ShowTab(true); Pick(packMine.Name); }
        else if (cur != null) { ShowTab(cur.Mine); Pick(cur.Name); }
        else ShowTab(false);
        tabs.Select(showMine ? 1 : 0, false);
        int start = App.StartTab; App.StartTab = -1;
        if (start >= 0) { tabs.Select(start, false); Shown += (s, e) => { if (start == 3) ShowSettings(); else if (start == 2) ShowCommunity(); else ShowTab(start == 1); }; }
        if (App.Installed) { status.ForeColor = UI.Green; status.Text = "Installed! Open BR4A Themes any time from your Desktop or the Start menu."; }
        if (App.Updated) { status.ForeColor = UI.Green; status.Text = "Updated to v" + App.Version + ". Enjoy!"; }

        // fade in, then look for updates / news
        var fade = new System.Windows.Forms.Timer { Interval = 15 };
        fade.Tick += (s, e) => { Opacity = Math.Min(1, Opacity + 0.08); if (Opacity >= 1) fade.Stop(); };
        Shown += (s, e) => { fade.Start(); new Thread(CheckOnline) { IsBackground = true }.Start(); };
        Bridge.OnFocus = () => Ui(new Action(BringToFront2));
        Bridge.OnTheme = data =>
        {
            string tmp = Path.Combine(Path.GetTempPath(), "vmt_web_" + Guid.NewGuid().ToString("N") + ".zip");
            File.WriteAllBytes(tmp, data);
            try { return (List<string>)Invoke(new Func<List<string>>(() => { var r = AddThemes(new[] { tmp }, true); BringToFront2(); return r; })); }
            finally { try { File.Delete(tmp); } catch { } }
        };
        Bridge.Start();
    }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try   // dark title bar in the app's own colour (Windows 10 / 11)
        {
            int on = 1; DwmSetWindowAttribute(Handle, 20, ref on, 4);
            int cap = UI.Bg.R | (UI.Bg.G << 8) | (UI.Bg.B << 16); DwmSetWindowAttribute(Handle, 35, ref cap, 4);
            int border = UI.Line.R | (UI.Line.G << 8) | (UI.Line.B << 16); DwmSetWindowAttribute(Handle, 34, ref border, 4);
        }
        catch { }
    }
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }

    // ---------- themes ----------
    static bool IsTheme(string dir) { return File.Exists(Path.Combine(dir, "colors.yaml")); }
    void LoadCatalog()
    {
        var list = new List<ThemeInfo>(); var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string baseDir in new[] { PackThemes, MyThemes })
        {
            if (!Directory.Exists(baseDir)) continue;
            foreach (string d in Directory.GetDirectories(baseDir))
            {
                string n = Path.GetFileName(d);
                if (!IsTheme(d) || !seen.Add(n)) continue;
                list.Add(new ThemeInfo { Name = n, Dir = d, Mine = Array.IndexOf(App.Builtin, n.ToLowerInvariant()) < 0 });
            }
        }
        catalog = list.OrderBy(t => t.Mine ? 100 : Array.IndexOf(App.Builtin, t.Name.ToLowerInvariant())).ThenBy(t => t.Name).ToList();
    }
    string ThumbFor(ThemeInfo t)
    {
        string p = Path.Combine(Thumbs, t.Name + ".jpg"); if (File.Exists(p)) return p;
        p = Path.Combine(t.Dir, "preview.jpg"); if (File.Exists(p)) return p;
        return MakePreview(t.Dir, 300);
    }
    // a picture of the theme made from its own background image (for themes that came without one)
    string MakePreview(string dir, int width)
    {
        string bmp = new[] { "potato", "banana", "default" }.Select(e => Path.Combine(dir, e, "bg.bmp")).FirstOrDefault(File.Exists);
        if (bmp == null) return null;
        try
        {
            using (var src = LoadImage(bmp))
            using (var dst = Scale(src, width))
            {
                string outp = Path.Combine(dir, "preview.jpg");
                try { dst.Save(outp, System.Drawing.Imaging.ImageFormat.Jpeg); }
                catch { outp = Path.Combine(Path.GetTempPath(), "vmt_" + Path.GetFileName(dir) + ".jpg"); dst.Save(outp, System.Drawing.Imaging.ImageFormat.Jpeg); }
                return outp;
            }
        }
        catch { return null; }
    }
    static Image LoadImage(string path) { return Image.FromStream(new MemoryStream(File.ReadAllBytes(path))); }
    static Bitmap Scale(Image src, int width)
    {
        int h = Math.Max(1, src.Height * width / src.Width); var b = new Bitmap(width, h);
        using (var g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(src, 0, 0, width, h); }
        return b;
    }
    // pre-sized card picture (cropped to fill), so scrolling stays smooth
    static Image CardPicture(string path)
    {
        try
        {
            using (var src = LoadImage(path))
            {
                const int W = 281, H = 172; var b = new Bitmap(W, H);
                float s = Math.Max((float)W / src.Width, (float)H / src.Height); float sw = W / s, sh = H / s;
                using (var g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(src, new Rectangle(0, 0, W, H), (src.Width - sw) / 2, 0, sw, sh, GraphicsUnit.Pixel); }
                return b;
            }
        }
        catch { return null; }
    }

    void ShowTab(bool mine)
    {
        HideSettings(); showMine = mine; onCommunity = false; LayoutHeader();
        int nMine = catalog.Count(t => t.Mine); tabs.Items[1] = nMine > 0 ? "My themes (" + nMine + ")" : "My themes"; tabs.Invalidate();
        flow.SuspendLayout();
        foreach (Control c in flow.Controls.Cast<Control>().ToList()) c.Dispose();
        flow.Controls.Clear(); cards.Clear(); flow.Reset();
        if (mine)
        {
            flow.Controls.Add(ActionTile("plus", "Design a theme", "Make your own in VoiceMeeter Customizer", UI.Accent, () => App.Open(App.CustomizerUrl)));
            flow.Controls.Add(ActionTile("plus", "Add theme", "Pick a theme .zip, or drop it on this window", UI.Blue, AddThemeDialog));
            flow.Controls.Add(ActionTile("heart", "Community themes", "Themes shared by other people", UI.Green, () => { tabs.Select(2, true); ShowCommunity(); }));
        }
        var shown = catalog.Where(t => t.Mine == mine).ToList();
        foreach (var t in shown) flow.Controls.Add(ThemeTile(t));
        if (!mine && shown.Count == 0)
            flow.Controls.Add(ActionTile("down", "Get the ready themes", "Click to download them", UI.Accent, RepairNow));
        flow.ResumeLayout();
        if (selected != null && cards.ContainsKey(selected)) Pick(selected); else { selected = null; UpdateButtons(); }
    }
    Tile ThemeTile(ThemeInfo t)
    {
        var tile = new Tile { Key = t.Name, Title = App.Title(t.Name), Note = t.Name == current ? "\u2713 on now" : null, AllowDrop = true };
        string th = ThumbFor(t); if (th != null) tile.Pic = CardPicture(th);
        tile.Click += (s, e) => Pick(t.Name); tile.DoubleClick += (s, e) => { Pick(t.Name); Apply(); };
        tile.DragEnter += OnDragEnter; tile.DragDrop += OnDragDrop;
        if (t.Mine)   // your own theme: right-click > Delete, to take it out of My themes
        {
            string nm = t.Name;
            var menu = new ContextMenuStrip();
            menu.Items.Add(L.T("Delete theme"), null, (s, e) => DeleteMyTheme(nm));
            menu.Opening += (s, e) => Pick(nm);
            tile.ContextMenuStrip = menu;
        }
        cards[t.Name] = tile; return tile;
    }
    // delete one of your own themes (My themes). The folder goes to the Recycle Bin; the theme files are never touched elsewhere.
    void DeleteMyTheme(string name)
    {
        ThemeInfo t = catalog.FirstOrDefault(x => x.Name == name);
        if (t == null || !t.Mine) return;
        string nice = App.Title(name);
        string warn = name == current
            ? L.T("\"" + nice + "\" is the theme you are using now.\n\nDelete it from My themes? VoiceMeeter keeps its current look until you apply another theme.")
            : L.T("Delete \"" + nice + "\" from My themes?\n\nIt goes to the Recycle Bin, so you can still get it back from there.");
        if (Msg.Show(warn, L.T("Delete theme"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            string dir = Path.Combine(MyThemes, name);
            if (Directory.Exists(dir))
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteDirectory(dir, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
            if (selected == name) selected = null;
            LoadCatalog(); ShowTab(true);
            Say(L.T("Deleted \"" + nice + "\"."), UI.Green);
        }
        catch (Exception ex) { App.Log(ex); Say(L.T("Could not delete it: ") + ex.Message, UI.Red); }
    }
    Tile ActionTile(string icon, string title, string note, Color col, Action onClick)
    {
        var tile = new Tile { Action = true, IconKind = icon, Title = title, Note = note, Tint = col, AllowDrop = true };
        tile.Click += (s, e) => onClick(); tile.DragEnter += OnDragEnter; tile.DragDrop += OnDragDrop;
        return tile;
    }
    void Pick(string name)
    {
        selected = name;
        foreach (var kv in cards) kv.Value.SetSelected(kv.Key == name);
        Tile p; if (cards.TryGetValue(name, out p)) flow.ShowCard(p);
        UpdateButtons();
    }
    void UpdateButtons()
    {
        btnApply.Enabled = selected != null && Editions(vmDir).Length > 0;
        btnApply.Text = selected != null ? "Apply  " + App.Title(selected) : "Pick a theme";
        ThemeInfo t = catalog.FirstOrDefault(x => x.Name == selected);
        btnShare.Visible = t != null && t.Mine;
    }

    // ---------- apply / uninstall (the bundled engine does the work) ----------
    void RunEngine(string args, string doing)
    {
        if (!File.Exists(Engine)) throw new Exception("The installer files are missing. Extract the whole zip and run VoiceMeeterThemes.exe from that folder.");
        SetBusy(true, doing);
        var psi = new ProcessStartInfo("powershell.exe",
            "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + Engine + "\" " + args + " -DocumentsPath \"" + docs + "\"" +
            (vmDir != null ? " -VoicemeeterDir \"" + vmDir.TrimEnd('\\') + "\"" : ""))
        { UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden };
        if (!Writable(vmDir)) { psi.Verb = "runas"; psi.Arguments += " -Elevated"; }
        Process p;
        try { p = Process.Start(psi); }
        catch (System.ComponentModel.Win32Exception) { SetBusy(false, "Cancelled. Nothing was changed."); throw new OperationCanceledException(); }   // "No" in the Windows prompt
        float pct = 2;
        while (!p.HasExited) { pct += (96 - pct) * 0.02f; fill.Width = (int)(bar.Width * pct / 100); Application.DoEvents(); Thread.Sleep(30); }
        while (fill.Width < bar.Width) { fill.Width = Math.Min(bar.Width, fill.Width + 24); Application.DoEvents(); Thread.Sleep(10); }
        if (p.ExitCode != 0) throw new Exception("The theme engine stopped with an error (code " + p.ExitCode + "). See %TEMP%\\VoicemeeterThemes_log.txt");
    }
    void SetBusy(bool busy, string text)
    {
        UseWaitCursor = busy; btnApply.Enabled = !busy && selected != null; btnRestore.Enabled = !busy; btnShare.Enabled = !busy;
        tabs.Enabled = !busy; bar.Visible = busy; if (busy) fill.Width = 0;
        status.ForeColor = UI.Text; status.Text = text; Application.DoEvents();
    }
    void Apply()
    {
        if (selected == null || !btnApply.Enabled) return;
        string name = selected;
        try
        {
            RunEngine("-Theme \"" + name + "\"", "Applying " + App.Title(name) + "... Voicemeeter restarts for a few seconds.");
            SetBusy(false, ""); current = CurrentTheme() ?? name; LoadCatalog(); ShowTab(showMine); Pick(name);
            status.ForeColor = UI.Green;
            ThemeInfo t = catalog.FirstOrDefault(x => x.Name == name);
            status.Text = "Done! " + App.Title(name) + " is on." + (t != null && t.Mine ? " Want to show it? Press Share my theme." : " Pick another one any time.");
            btnRestore.Enabled = true;
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { SetBusy(false, "Something went wrong. Nothing else was changed."); status.ForeColor = UI.Red; Msg.Show(ex.Message, "BR4A Themes", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        UpdateButtons();
    }
    void Uninstall()
    {
        if (Msg.Show("Uninstall BR4A Themes?\n\nVoicemeeter goes back to its normal look and the files this app added are removed.\nYour own themes (My themes) and your Voicemeeter settings are kept.",
                            "BR4A Themes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            RunEngine("-Restore", "Putting Voicemeeter back to normal...");
            SetBusy(false, "Uninstalled. Voicemeeter is back to normal. Open this app again any time.");
            current = null; LoadCatalog(); if (onCommunity) ShowCommunity(); else ShowTab(showMine); btnRestore.Enabled = false;
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { SetBusy(false, "Could not uninstall."); Msg.Show(ex.Message, "BR4A Themes", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // ---------- add a theme (zip from the community page or from VoiceMeeter Customizer) ----------
    void AddThemeDialog()
    {
        using (var d = new OpenFileDialog { Filter = "Theme (*.zip)|*.zip", Title = L.T("Add a theme"), Multiselect = true })
            if (d.ShowDialog(this) == DialogResult.OK) AddThemes(d.FileNames);
    }
    void OnDragEnter(object s, DragEventArgs e)
    {
        var f = e.Data.GetData(DataFormats.FileDrop) as string[];
        e.Effect = f != null && f.Any(x => x.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) ? DragDropEffects.Copy : DragDropEffects.None;
    }
    void OnDragDrop(object s, DragEventArgs e)
    {
        var f = e.Data.GetData(DataFormats.FileDrop) as string[];
        if (f != null) Ui(new Action(() => AddThemes(f.Where(x => x.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)).ToArray())));
    }
    List<string> AddThemes(string[] zips) { return AddThemes(zips, false); }
    List<string> AddThemes(string[] zips, bool fromWeb)
    {
        var added = new List<string>();
        foreach (string z in zips)
        {
            try { added.AddRange(ImportZip(z)); }
            catch (Exception ex) { Msg.Show("Could not add " + Path.GetFileName(z) + ":\n\n" + ex.Message, "BR4A Themes", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        if (added.Count == 0) { if (zips.Length > 0 && !fromWeb) Msg.Show("No theme was found in that zip.", "BR4A Themes", MessageBoxButtons.OK, MessageBoxIcon.Information); return added; }
        LoadCatalog(); ShowTab(true); tabs.Select(1, true); Pick(added[0]);
        status.ForeColor = UI.Green;
        status.Text = (fromWeb ? "Your theme from VoiceMeeter Customizer is here: " : "Added: ") + string.Join(", ", added.Select(App.Title)) + ". Press Apply to use it.";
        return added;
    }
    void BringToFront2()
    {
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Show(); Activate(); TopMost = true; TopMost = false;
    }
    // only the theme's own files are copied (colors.yaml and the .bmp images); anything else in the zip is ignored
    List<string> ImportZip(string zip) { return ImportZip(zip, false); }
    List<string> ImportZip(string zip, bool keepExisting)
    {
        var added = new List<string>();
        string tmp = Path.Combine(Path.GetTempPath(), "vmt_add_" + Guid.NewGuid().ToString("N"));
        try
        {
            ZipFile.ExtractToDirectory(zip, tmp);
            var dirs = new List<string>(); if (IsTheme(tmp)) dirs.Add(tmp);
            dirs.AddRange(Directory.GetDirectories(tmp, "*", SearchOption.AllDirectories).Where(IsTheme));
            foreach (string d in dirs)
            {
                string raw = d == tmp ? Path.GetFileNameWithoutExtension(zip) : Path.GetFileName(d);
                string name = Regex.Replace(raw.ToLowerInvariant(), "[^a-z0-9_]+", "_").Trim('_');
                name = Regex.Replace(name, "_?voicemeeter_theme$", ""); if (name.Length == 0) name = "my_theme";
                if (Array.IndexOf(App.Builtin, name) >= 0) name += "_custom";
                if (!new[] { "potato", "banana", "default" }.Any(e => File.Exists(Path.Combine(d, e, "bg.bmp")))) continue;
                string dest = Path.Combine(MyThemes, name);
                if (keepExisting) { int k = 2; string b0 = name; while (Directory.Exists(dest)) { name = b0 + "_" + k++; dest = Path.Combine(MyThemes, name); } }   // never replace your own theme
                if (Directory.Exists(dest)) Directory.Delete(dest, true);
                Directory.CreateDirectory(dest);
                File.Copy(Path.Combine(d, "colors.yaml"), Path.Combine(dest, "colors.yaml"));
                foreach (string ed in new[] { "potato", "banana", "default" })
                {
                    string sd = Path.Combine(d, ed); if (!Directory.Exists(sd)) continue;
                    Directory.CreateDirectory(Path.Combine(dest, ed));
                    foreach (string b in Directory.GetFiles(sd, "*.bmp")) File.Copy(b, Path.Combine(dest, ed, Path.GetFileName(b)));
                    // a picture for each channel (BR4A version of VoiceMeeter Chroma): slots\<sx>_<sy>_<dx>_<dy>.bmp
                    string slots = Path.Combine(sd, "slots");
                    if (Directory.Exists(slots))
                    {
                        Directory.CreateDirectory(Path.Combine(dest, ed, "slots"));
                        foreach (string b in Directory.GetFiles(slots, "*.bmp").Where(b => Regex.IsMatch(Path.GetFileName(b), @"^\d{1,4}_\d{1,4}_\d{1,4}_\d{1,4}\.bmp$")).Take(64))
                            File.Copy(b, Path.Combine(dest, ed, "slots", Path.GetFileName(b)));
                    }
                }
                // a picture that came with it (VoiceMeeter Customizer puts one in installer\thumbs)
                string th = Directory.GetFiles(tmp, Path.GetFileName(d) + ".jpg", SearchOption.AllDirectories).FirstOrDefault()
                            ?? (File.Exists(Path.Combine(d, "preview.jpg")) ? Path.Combine(d, "preview.jpg") : null);
                if (th != null) File.Copy(th, Path.Combine(dest, "preview.jpg"), true); else MakePreview(dest, 300);
                added.Add(name);
            }
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
        return added;
    }

    // ---------- community: themes other people shared (checked by br4a first) ----------
    List<Dictionary<string, object>> community; string communityError; bool communityLoading;
    string CommunityCache { get { return Path.Combine(Settings, "community"); } }
    void ShowCommunity()
    {
        HideSettings(); onCommunity = true; selected = null; LayoutHeader();
        flow.SuspendLayout();
        foreach (Control c in flow.Controls.Cast<Control>().ToList()) c.Dispose();
        flow.Controls.Clear(); cards.Clear(); flow.Reset();
        flow.Controls.Add(ActionTile("heart", "Share yours", "Pick your theme in My themes, then press Share my theme", UI.Green, () => { tabs.Select(1, true); ShowTab(true); }));
        if (community == null)
        {
            if (communityError != null)
                flow.Controls.Add(ActionTile("down", "Could not load", "Check your internet, then click here to try again", UI.Red, () => { communityError = null; ShowCommunity(); }));
            else
            {
                flow.Controls.Add(ActionTile("down", "Loading...", "Getting the community themes", UI.Blue, () => { }));
                if (!communityLoading) { communityLoading = true; new Thread(LoadCommunity) { IsBackground = true }.Start(); }
            }
        }
        else if (community.Count == 0)
            flow.Controls.Add(ActionTile("plus", "No themes yet", "Be the first one to share a theme!", UI.Blue, () => { tabs.Select(1, true); ShowTab(true); }));
        else
            foreach (var m in community) flow.Controls.Add(CommunityTile(m));
        flow.ResumeLayout();
        UpdateButtons();
        status.ForeColor = UI.Muted;
        status.Text = community != null && community.Count > 0 ? "Click a theme to add it to My themes." : "Themes made by people who use BR4A Themes.";
    }
    void LoadCommunity()
    {
        List<Dictionary<string, object>> list = null; string err = null;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App"; wc.Encoding = Encoding.UTF8;
                var js = new JavaScriptSerializer();
                var res = js.Deserialize<Dictionary<string, object>>(wc.DownloadString(App.CommunityData + "/index.json?t=" + DateTime.UtcNow.Ticks / 600000000));
                list = ((System.Collections.ArrayList)res["themes"]).Cast<Dictionary<string, object>>()
                       .Where(m => Regex.IsMatch(Get(m, "id") ?? "", "^[0-9a-f]{32}$")).ToList();
                Directory.CreateDirectory(CommunityCache);
                foreach (var m in list)
                {
                    string pic = Path.Combine(CommunityCache, Get(m, "id") + ".jpg");
                    if (!File.Exists(pic)) try { wc.DownloadFile(App.CommunityData + "/themes/" + Get(m, "id") + "/preview.jpg", pic); } catch { }
                }
            }
        }
        catch (Exception ex) { err = ex.Message; }
        try
        {
            Ui(new Action(() =>
            {
                communityLoading = false; community = list; communityError = list == null ? (err ?? "error") : null;
                if (onCommunity) ShowCommunity();
            }));
        }
        catch { }
    }
    Tile CommunityTile(Dictionary<string, object> m)
    {
        string id = Get(m, "id"), name = Get(m, "name") ?? "Theme", by = Get(m, "author") ?? "";
        var tile = new Tile { Key = "community:" + id, Title = name, Note = by.Length > 0 ? "by " + (by.Length > 16 ? by.Substring(0, 16) + "…" : by) : null };
        string pic = Path.Combine(CommunityCache, id + ".jpg"); if (File.Exists(pic)) tile.Pic = CardPicture(pic);
        tile.Click += (s, e) => InstallCommunity(id, name);
        if (OwnerKey != null)   // only on the owner's PC: right-click > Delete from Community
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add(L.T("Delete from Community"), null, (s, e) => DeleteCommunity(id, name));
            tile.ContextMenuStrip = menu;
        }
        tips.SetToolTip(tile, L.T(name + (by.Length > 0 ? " by " + by : "") + "\nClick to add it to My themes"));
        return tile;
    }
    // the owner's key (only on br4a's PC): it signs "delete" requests, the bot checks the signature
    string OwnerKey { get { try { string f = Path.Combine(Settings, "owner.key"); return File.Exists(f) ? File.ReadAllText(f).Trim() : null; } catch { return null; } } }
    void DeleteCommunity(string id, string name)
    {
        if (Msg.Show("Delete " + name + " from Community for everyone?", "Community", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        string key = OwnerKey; if (key == null) return;
        status.ForeColor = UI.Text; status.Text = "Deleting " + name + "...";
        new Thread(() =>
        {
            string err = null;
            try
            {
                string sig;
                using (var h = new System.Security.Cryptography.HMACSHA256(Encoding.UTF8.GetBytes(key)))
                    sig = BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes("delete:" + id))).Replace("-", "").ToLowerInvariant();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var js = new JavaScriptSerializer();
                using (var wc = new WebClient())
                {
                    wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App"; wc.Encoding = Encoding.UTF8;
                    string hook = Get(js.Deserialize<Dictionary<string, object>>(wc.DownloadString(App.CommunityData + "/config.json?t=" + DateTime.UtcNow.Ticks)), "webhook");
                    if (string.IsNullOrEmpty(hook) || !hook.StartsWith("https://discord.com/api/webhooks/")) throw new Exception("no address");
                    string content = "{\"delete\":\"" + id + "\",\"sig\":\"" + sig + "\"}";
                    string payload = js.Serialize(new Dictionary<string, object> { { "content", content }, { "allowed_mentions", new Dictionary<string, object> { { "parse", new string[0] } } } });
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.UploadString(hook + "?wait=true", "POST", payload);
                }
            }
            catch (Exception ex) { err = ex.Message; }
            Ui(new Action(() =>
            {
                if (err != null) { status.ForeColor = UI.Red; status.Text = "Could not delete " + name + ": " + err; return; }
                if (community != null) community.RemoveAll(m => Get(m, "id") == id);
                status.ForeColor = UI.Green; status.Text = "Deleted " + name + " from Community.";
                if (onCommunity) ShowCommunity();
            }));
        }) { IsBackground = true }.Start();
    }
    void InstallCommunity(string id, string name)
    {
        if (communityLoading) return;
        communityLoading = true; status.ForeColor = UI.Text; status.Text = "Adding " + name + "..."; UseWaitCursor = true;
        new Thread(() =>
        {
            string zip = Path.Combine(Path.GetTempPath(), "vmt_cm_" + id + ".zip"); Exception err = null;
            try
            {
                using (var wc = new WebClient()) { wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App"; wc.DownloadFile(App.CommunityData + "/themes/" + id + "/theme.zip", zip); }
            }
            catch (Exception ex) { err = ex; }
            Ui(new Action(() =>
            {
                communityLoading = false; UseWaitCursor = false;
                if (err != null) { status.ForeColor = UI.Red; status.Text = "Could not download " + name + ". Check your internet and try again."; return; }
                try
                {
                    var added = ImportZip(zip, true);
                    if (added.Count == 0) throw new Exception("No theme was found in it.");
                    LoadCatalog(); ShowTab(true); tabs.Select(1, true); Pick(added[0]);
                    status.ForeColor = UI.Green; status.Text = "Added " + name + " to My themes. Press Apply to use it.";
                }
                catch (Exception ex) { status.ForeColor = UI.Red; status.Text = "Could not add " + name + ": " + ex.Message; }
                finally { try { File.Delete(zip); } catch { } }
            }));
        }) { IsBackground = true }.Start();
    }

    // ---------- share: upload your theme; br4a checks it, then everyone sees it in Community ----------
    void Share(string name)
    {
        ThemeInfo t = catalog.FirstOrDefault(x => x.Name == name); if (t == null) return;
        string nameFile = Path.Combine(Settings, "author.txt"), last = "";
        try { if (File.Exists(nameFile)) last = File.ReadAllText(nameFile).Trim(); } catch { }
        string author = Microsoft.VisualBasic.Interaction.InputBox(
            L.T("Share " + App.Title(name) + " with everyone who uses BR4A Themes.\n\nYour name (shown with your theme):"), L.T("Share my theme"), last).Trim();
        if (author.Length == 0) return;
        using (var dlg = new ShareDisclaimerDialog(App.Title(name)))
        {
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
        }
        if (author.Length > 32) author = author.Substring(0, 32);
        try { Directory.CreateDirectory(Settings); File.WriteAllText(nameFile, author); } catch { }

        string tmp = Path.Combine(Path.GetTempPath(), "vmt_share_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(tmp);
        string zip = Path.Combine(tmp, "theme.zip"), pic = Path.Combine(t.Dir, "preview.jpg");
        try
        {
            if (!File.Exists(pic)) pic = MakePreview(t.Dir, 640);
            if (pic == null) throw new Exception("Could not make a picture of your theme.");
            using (var za = ZipFile.Open(zip, ZipArchiveMode.Create))
                foreach (string f in Directory.GetFiles(t.Dir, "*", SearchOption.AllDirectories))
                {
                    string rel = f.Substring(t.Dir.Length).TrimStart('\\').Replace('\\', '/');
                    if (rel.Equals("colors.yaml", StringComparison.OrdinalIgnoreCase) || rel.Equals("preview.jpg", StringComparison.OrdinalIgnoreCase)
                        || Regex.IsMatch(rel, "^(potato|banana|default)/[A-Za-z0-9_\\-]{1,40}\\.bmp$", RegexOptions.IgnoreCase)
                        || Regex.IsMatch(rel, @"^(potato|banana|default)/slots/\d{1,4}_\d{1,4}_\d{1,4}_\d{1,4}\.bmp$", RegexOptions.IgnoreCase))
                        za.CreateEntryFromFile(f, name + "/" + rel);
                }
        }
        catch (Exception ex) { Msg.Show(ex.Message, "Share my theme", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        SetBusy(true, "Sending " + App.Title(name) + "...");
        string title = App.Title(name);
        new Thread(() =>
        {
            string err = null; bool offline = false;
            try
            {
                if (new FileInfo(zip).Length > 9 * 1024 * 1024) throw new Exception("Your theme is too big to send (more than 9 MB).");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var js = new JavaScriptSerializer();
                for (int attempt = 0; ; attempt++)
                {
                    string hook;
                    using (var wc = new WebClient())
                    {
                        wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App"; wc.Encoding = Encoding.UTF8;
                        hook = Get(js.Deserialize<Dictionary<string, object>>(wc.DownloadString(App.CommunityData + "/config.json?t=" + DateTime.UtcNow.Ticks)), "webhook");
                    }
                    if (string.IsNullOrEmpty(hook) || !hook.StartsWith("https://discord.com/api/webhooks/")) throw new WebException("no upload address");
                    string boundary = "----vmt" + Guid.NewGuid().ToString("N");
                    var body = new MemoryStream();
                    Action<string> w = x => { var b = Encoding.UTF8.GetBytes(x); body.Write(b, 0, b.Length); };
                    string info = js.Serialize(new Dictionary<string, string> { { "name", title }, { "author", author }, { "app", App.Version } });
                    string payload = js.Serialize(new Dictionary<string, object> { { "content", info }, { "allowed_mentions", new Dictionary<string, object> { { "parse", new string[0] } } } });
                    const string NL = "\r\n";
                    w("--" + boundary + NL + "Content-Disposition: form-data; name=\"payload_json\"" + NL + "Content-Type: application/json" + NL + NL + payload + NL);
                    int fi = 0;
                    foreach (var f in new[] { new[] { zip, "theme.zip", "application/zip" }, new[] { pic, "preview.jpg", "image/jpeg" } })
                    {
                        w("--" + boundary + NL + "Content-Disposition: form-data; name=\"files[" + fi++ + "]\"; filename=\"" + f[1] + "\"" + NL + "Content-Type: " + f[2] + NL + NL);
                        var bytes = File.ReadAllBytes(f[0]); body.Write(bytes, 0, bytes.Length); w(NL);
                    }
                    w("--" + boundary + "--" + NL);
                    try
                    {
                        using (var wc = new WebClient())
                        {
                            wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App";
                            wc.Headers[HttpRequestHeader.ContentType] = "multipart/form-data; boundary=" + boundary;
                            wc.UploadData(hook + "?wait=true", "POST", body.ToArray());
                        }
                        break;
                    }
                    catch (WebException ex)   // the address was just changed: read the new one once
                    {
                        var r = ex.Response as HttpWebResponse;
                        if (attempt == 0 && r != null && (int)r.StatusCode == 404) { Thread.Sleep(1500); continue; }
                        if (r != null && (int)r.StatusCode == 429) { err = "Too many themes are being sent right now. Try again in a few minutes."; break; }
                        throw;
                    }
                }
            }
            catch (WebException ex)
            {
                var r = ex.Response as HttpWebResponse;
                if (r == null) offline = true;
                else
                {
                    try { using (var sr = new StreamReader(r.GetResponseStream())) err = Get(new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(sr.ReadToEnd()), "error"); } catch { }
                    if (err == null) err = "The server said no (" + (int)r.StatusCode + ").";
                }
            }
            catch (Exception ex) { err = ex.Message; }
            finally { try { Directory.Delete(tmp, true); } catch { } }
            Ui(new Action(() =>
            {
                if (!offline && err == null)
                {
                    SetBusy(false, ""); status.ForeColor = UI.Green; status.Text = "Sent! " + title + " is now in Community for everyone.";
                }
                else if (offline)
                {
                    SetBusy(false, "Could not reach the community server.");
                    if (Msg.Show("Could not reach the community server right now.\n\nShare it on the GitHub page instead?", "Share my theme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        ShareOnGithub(name);
                }
                else { SetBusy(false, "Not sent."); status.ForeColor = UI.Red; Msg.Show(err, "Share my theme", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                UpdateButtons();
            }));
        }) { IsBackground = true }.Start();
    }

    // ---------- share your theme on the GitHub page (used when the community server cannot be reached) ----------
    void ShareOnGithub(string name)
    {
        ThemeInfo t = catalog.FirstOrDefault(x => x.Name == name); if (t == null) return;
        string desk = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        string zip = Path.Combine(desk, name + "-voicemeeter-theme.zip");
        if (File.Exists(zip)) File.Delete(zip);
        using (var za = ZipFile.Open(zip, ZipArchiveMode.Create))
        {
            foreach (string f in Directory.GetFiles(t.Dir, "*", SearchOption.AllDirectories))
            {
                string rel = f.Substring(t.Dir.Length).TrimStart('\\');
                if (rel.Equals("colors.yaml", StringComparison.OrdinalIgnoreCase) || rel.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) || rel.Equals("preview.jpg", StringComparison.OrdinalIgnoreCase))
                    za.CreateEntryFromFile(f, name + "/" + rel.Replace('\\', '/'));
            }
        }
        // a big picture of the theme on the clipboard, ready to paste into the post
        string bmp = new[] { "potato", "banana", "default" }.Select(e => Path.Combine(t.Dir, e, "bg.bmp")).FirstOrDefault(File.Exists);
        string png = Path.Combine(desk, name + "-voicemeeter-theme.png");
        if (bmp != null)
        {
            using (var src = LoadImage(bmp)) using (var big = Scale(src, Math.Min(1280, src.Width)))
            {
                big.Save(png, System.Drawing.Imaging.ImageFormat.Png);
                try { Clipboard.SetImage(big); } catch { }
            }
        }
        var eds = new List<string>();
        if (Directory.Exists(Path.Combine(t.Dir, "potato"))) eds.Add("Potato");
        if (Directory.Exists(Path.Combine(t.Dir, "banana"))) eds.Add("Banana");
        if (Directory.Exists(Path.Combine(t.Dir, "default"))) eds.Add("Standard");
        string body =
            "## \U0001F3A8 " + App.Title(name) + "\n\n" +
            "**Colours:** " + Colours(t.Dir) + "\n" +
            "**Works on:** " + string.Join(", ", eds) + "\n\n" +
            "**Screenshot:** _(click here and press Ctrl+V, the picture of your theme is already copied)_\n\n\n" +
            "**Theme file:** _(drag " + Path.GetFileName(zip) + " from your Desktop here)_\n\n\n" +
            "**About my theme:** _(write anything you like)_\n\n\n" +
            "---\n_Get it: download the zip above, open **BR4A Themes** > **My themes** > **Add theme**. Made with [BR4A Themes](" + App.RepoUrl + ")._\n";
        App.Open(App.ShareUrl + "&title=" + Uri.EscapeDataString(App.Title(name)) + "&body=" + Uri.EscapeDataString(body));
        try { Process.Start("explorer.exe", "/select,\"" + zip + "\""); } catch { }
        Msg.Show("Your theme is ready to share!\n\n" +
                        "1.  In the page that opened, click under \"Screenshot\" and press Ctrl+V.\n" +
                        "2.  Drag " + Path.GetFileName(zip) + " (on your Desktop) into the page.\n" +
                        "3.  Write anything you like and press \"Start discussion\".\n\n" +
                        "You need a free GitHub account to post.", "Share my theme", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    static string Colours(string dir)
    {
        try
        {
            var pal = new Dictionary<string, string>();
            foreach (Match m in Regex.Matches(File.ReadAllText(Path.Combine(dir, "colors.yaml")), "^\\s+(\\w+):\\s+&\\w+\\s+\"(#[0-9a-fA-F]{6})\"", RegexOptions.Multiline))
                if (!pal.ContainsKey(m.Groups[1].Value)) pal[m.Groups[1].Value] = m.Groups[2].Value.ToLowerInvariant();
            var parts = new List<string>();
            foreach (var kv in new[] { new[] { "base", "Background" }, new[] { "text", "Text" }, new[] { "mauve", "Main accent" }, new[] { "red", "Second accent" }, new[] { "green", "Meters" } })
                if (pal.ContainsKey(kv[0])) parts.Add(kv[1] + " `" + pal[kv[0]] + "`");
            return parts.Count > 0 ? string.Join(", ", parts) : "_(write your colours)_";
        }
        catch { return "_(write your colours)_"; }
    }

    // ---------- updates + announcements from GitHub ----------
    void CheckOnline()
    {
        if (Broken()) { Ui(new Action(RepairNow)); return; }
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var js = new JavaScriptSerializer();
            using (var wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App"; wc.Encoding = Encoding.UTF8;
                try
                {
                    var rel = js.Deserialize<Dictionary<string, object>>(wc.DownloadString("https://api.github.com/repos/" + App.Repo + "/releases/latest"));
                    Version latest; string tag = Regex.Replace(Regex.Replace((string)rel["tag_name"], "^[vV]", ""), "[^0-9.].*$", "");
                    string engine = Setup.IsInstalled(root) ? Setup.EngineVersion() : App.Version;
                    bool repair = Version.TryParse(tag, out latest) && latest == Version.Parse(App.Version) && engine != null && engine != App.Version;
                    if (repair)   // an earlier update stopped half way: finish it now
                    {
                        string fix = null; var fa = rel.ContainsKey("assets") ? rel["assets"] as System.Collections.ArrayList : null;
                        if (fa != null) foreach (Dictionary<string, object> a in fa) if (Get(a, "name") == "VoiceMeeterThemes.zip") fix = Get(a, "browser_download_url");
                        if (fix != null) { Ui(new Action(() => { ShowNews("Finishing the update...", "", null, null, Color.FromArgb(52, 44, 16), UI.Gold); updateZip = fix; StartUpdate(); })); return; }
                    }
                    if (Version.TryParse(tag, out latest) && latest > Version.Parse(App.Version))
                    {
                        string url = (string)rel["html_url"], zip = null;
                        var assets = rel.ContainsKey("assets") ? rel["assets"] as System.Collections.ArrayList : null;
                        if (assets != null) foreach (Dictionary<string, object> a in assets) if (Get(a, "name") == "VoiceMeeterThemes.zip") zip = Get(a, "browser_download_url");
                        Ui(new Action(() =>
                        {
                            ShowNews("New version v" + tag + " is out! You have v" + App.Version + ".", zip != null ? "Update now" : "Download", url, null, Color.FromArgb(52, 44, 16), UI.Gold);
                            updateZip = zip;
                        }));
                        return;   // the update is the most important message
                    }
                }
                catch { }
                wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App";
                string raw = wc.DownloadString(App.NewsUrl + "?t=" + DateTime.UtcNow.Ticks);
                var news = js.Deserialize<Dictionary<string, object>>(raw);
                Ui(new Action(() => ApplyConfig(news)));
                try { Directory.CreateDirectory(Settings); File.WriteAllText(ConfigCache, raw); } catch { }
                var msgs = news.ContainsKey("messages") ? news["messages"] as System.Collections.ArrayList : null;
                if (msgs == null) return;
                foreach (Dictionary<string, object> m in msgs)
                {
                    string id = Get(m, "id"), text = Text2(m, "text");
                    if (string.IsNullOrEmpty(text) || Seen(id)) continue;
                    string minV = Get(m, "minVersion"), maxV = Get(m, "maxVersion");
                    if (!string.IsNullOrEmpty(minV) && Version.Parse(App.Version) < Version.Parse(minV)) continue;
                    if (!string.IsNullOrEmpty(maxV) && Version.Parse(App.Version) > Version.Parse(maxV)) continue;
                    string link = Get(m, "link"), btn = Text2(m, "button");
                    Ui(new Action(() => ShowNews(text, string.IsNullOrEmpty(btn) ? "Open" : btn, string.IsNullOrEmpty(link) ? null : link, id, Color.FromArgb(26, 30, 58), UI.Blue)));
                    return;
                }
            }
        }
        catch { }   // offline: no banner
    }
    // download the new version, put it over this one and restart (no browser, no zip to extract)
    void StartUpdate()
    {
        newsBtn.Enabled = false; newsClose.Enabled = false; newsText.Text = dlLabel + "0%";
        string tmp = Path.Combine(Path.GetTempPath(), "vmt_update_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp); string zip = Path.Combine(tmp, "VoiceMeeterThemes.zip");
        var wc = new WebClient(); wc.Headers[HttpRequestHeader.UserAgent] = "VoiceMeeterThemes-App";
        wc.DownloadProgressChanged += (s, e) => newsText.Text = dlLabel + e.ProgressPercentage + "%";
        wc.DownloadFileCompleted += (s, e) =>
        {
            wc.Dispose();
            try
            {
                if (e.Error != null) throw e.Error;
                newsText.Text = "Installing the update..."; Application.DoEvents();
                string ex = Path.Combine(tmp, "x"); ZipFile.ExtractToDirectory(zip, ex);
                string pkg = Directory.GetFiles(ex, "VoiceMeeterThemes.exe", SearchOption.AllDirectories).Select(Path.GetDirectoryName).FirstOrDefault();
                if (pkg == null) throw new Exception("The update file looks wrong.");
                Setup.CopyPackage(pkg); Setup.Shortcuts();
                string here = AppDomain.CurrentDomain.BaseDirectory;
                string clean = !Setup.IsInstalled(here) && Setup.IsPackage(here) ? " --cleanup \"" + here.TrimEnd('\\') + "\"" : "";
                Process.Start(Setup.Exe, "--updated" + clean + (selected != null ? " --select \"" + selected + "\"" : ""));
                Close();
            }
            catch (Exception err)
            {
                App.Log(err); newsBtn.Enabled = newsClose.Enabled = true; updateZip = null; newsBtn.Text = "Download";
                newsText.Text = "Could not update automatically. Download it here:";
            }
        };
        wc.DownloadFileAsync(new Uri(updateZip), zip);
    }
    string ConfigCache { get { return Path.Combine(Settings, "config.json"); } }
    // texts and links you can change in announcements.json on GitHub; every app picks them up the next time it opens
    void ApplyConfig(Dictionary<string, object> c)
    {
        if (c == null) return;
        string v;
        if ((v = Text2(c, "notice")) != null) { caution.Text = v; caution.Visible = v.Length > 0; caution.Invalidate(); }
        if ((v = Text2(c, "shareNote")) != null) { btnShare.Sub = v; btnShare.Invalidate(); }
        if ((v = Get(c, "discord")) != null && v.Length > 0) { App.Discord = v; discordChip.Label = v; tips.SetToolTip(discordChip, L.T("Discord: " + v + " (click to copy)")); discordChip.Invalidate(); }
        if ((v = Text2(c, "title")) != null && v.Length > 0) head.Text = v;
        if ((v = Get(c, "credit")) != null && v.Length > 0) githubChip.Label = v;
        if ((v = Get(c, "window")) != null && v.Length > 0) Text = v;
        LayoutHeader();
        if ((v = Get(c, "communityData")) != null && v.StartsWith("https://")) App.CommunityData = v.TrimEnd('/');
        if ((v = Get(c, "github")) != null && v.StartsWith("https://")) { App.GithubUrl = v; tips.SetToolTip(githubChip, v.Replace("https://", "")); }
        if ((v = Get(c, "community")) != null && v.StartsWith("https://")) App.CommunityUrl = v;
        if ((v = Get(c, "customizer")) != null && v.StartsWith("https://")) App.CustomizerUrl = v;
    }
    static string Text2(Dictionary<string, object> m, string k) { return (L.Ar ? Get(m, k + "_ar") : null) ?? Get(m, k); }
    static string Get(Dictionary<string, object> m, string k) { object v; return m.TryGetValue(k, out v) && v != null ? v.ToString() : null; }
    void ShowNews(string text, string button, string link, string id, Color back, Color btnColor)
    {
        newsText.Text = text; newsLink = link; newsId = id; news.BackColor = back;
        newsBtn.Text = button; newsBtn.Fill = btnColor; newsBtn.Ink = btnColor == UI.Gold ? Color.Black : Color.White; newsBtn.Visible = link != null;
        newsText.Width = link != null ? 276 : 384; newsClose.Fill = UI.Mix(back, Color.White, 0.08f); news.Visible = true; news.BringToFront();
        newsBtn.Invalidate(); newsClose.Invalidate(); LayoutHeader();
    }
    bool Seen(string id) { try { return id != null && File.Exists(Path.Combine(Settings, "seen.txt")) && File.ReadAllLines(Path.Combine(Settings, "seen.txt")).Contains(id); } catch { return false; } }
    void Remember(string id) { try { Directory.CreateDirectory(Settings); File.AppendAllText(Path.Combine(Settings, "seen.txt"), id + Environment.NewLine); } catch { } }

    // ---------- Voicemeeter ----------
    static readonly string[][] Exes = {
        new[] { "voicemeeter8x64.exe", "Potato" }, new[] { "voicemeeter8.exe", "Potato" }, new[] { "voicemeeterpro_x64.exe", "Banana" },
        new[] { "voicemeeterpro.exe", "Banana" }, new[] { "voicemeeter_x64.exe", "Standard" }, new[] { "voicemeeter.exe", "Standard" } };
    static string FindVoicemeeter()
    {
        string def = @"C:\Program Files (x86)\VB\Voicemeeter";
        if (Directory.Exists(def)) return def;
        foreach (string key in new[] { @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall" })
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(key))
                {
                    if (k == null) continue;
                    foreach (string sk in k.GetSubKeyNames())
                        using (var s = k.OpenSubKey(sk))
                        {
                            string dn = s == null ? null : s.GetValue("DisplayName") as string;
                            if (dn == null || !(dn.StartsWith("VB:Voicemeeter") || dn.StartsWith("Voicemeeter"))) continue;
                            string loc = (s.GetValue("InstallLocation") as string ?? "").Trim('"');
                            if (loc.Length == 0) { string u = (s.GetValue("UninstallString") as string ?? "").Replace("\"", ""); if (u.Length > 0) loc = Path.GetDirectoryName(u); }
                            if (Directory.Exists(loc)) return loc;
                        }
                }
            }
            catch { }
        }
        return def;
    }
    static string[] Editions(string dir)
    {
        if (dir == null || !Directory.Exists(dir)) return new string[0];
        return Exes.Where(e => File.Exists(Path.Combine(dir, e[0]))).Select(e => e[1]).Distinct().ToArray();
    }
    bool HasThemedCopy() { return vmDir != null && Directory.Exists(vmDir) && Directory.GetFiles(vmDir, "*_vmchroma.exe").Length > 0; }
    bool IsOutdated()
    {
        try
        {
            foreach (var e in Exes)
            {
                string o = Path.Combine(vmDir, e[0]), c = Path.Combine(vmDir, e[0].Replace(".exe", "_vmchroma.exe"));
                if (!File.Exists(o) || !File.Exists(c)) continue;
                if (File.GetLastWriteTimeUtc(o) > File.GetLastWriteTimeUtc(c) || FileVersionInfo.GetVersionInfo(o).FileVersion != FileVersionInfo.GetVersionInfo(c).FileVersion) return true;
            }
        }
        catch { }
        return false;
    }
    static bool Writable(string dir)
    {
        try { string f = Path.Combine(dir, ".vmthemes_" + Process.GetCurrentProcess().Id); File.WriteAllText(f, "x"); File.Delete(f); return true; } catch { return false; }
    }
    string CurrentTheme()
    {
        try
        {
            bool inTheme = false;
            foreach (string l in File.ReadAllLines(Path.Combine(VmDocs, "vmchroma.yaml")))
            {
                if (Regex.IsMatch(l, "^theme:\\s*$")) { inTheme = true; continue; }
                if (inTheme && Regex.IsMatch(l, "^\\S")) break;
                Match m = Regex.Match(l, "^\\s+(banana|potato|default):\\s*(\\S+)");
                if (inTheme && m.Success) return m.Groups[2].Value;
            }
        }
        catch { }
        return null;
    }
}