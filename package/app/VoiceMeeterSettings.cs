// The "VoiceMeeter Settings" tab: window size, text, meters, mouse wheel, app names, and quick actions.
// The look / behaviour settings are kept in Documents\Voicemeeter\vmchroma.yaml (comments in the file are kept).
// The quick actions use VoicemeeterRemote.dll, which comes with Voicemeeter.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

// ---------- vmchroma.yaml: change single values, leave everything else as it is ----------
class ChromaConfig
{
    readonly string path; readonly string nl; readonly List<string> lines;
    public ChromaConfig(string file)
    {
        path = file; string t = File.ReadAllText(file, Encoding.UTF8).TrimStart('\uFEFF');
        nl = t.Contains("\r\n") ? "\r\n" : "\n"; lines = Regex.Split(t, "\r?\n").ToList();
    }
    public void Save() { File.WriteAllText(path, string.Join(nl, lines), new UTF8Encoding(false)); }

    int Section(string name) { return lines.FindIndex(l => Regex.IsMatch(l, "^" + name + @":\s*(#.*)?$")); }
    int Key(string section, string key)
    {
        int s = Section(section); if (s < 0) return -1;
        for (int i = s + 1; i < lines.Count && !Regex.IsMatch(lines[i], @"^[^\s#]"); i++)
            if (Regex.IsMatch(lines[i], @"^\s+" + key + @":(\s|$)")) return i;
        return -1;
    }
    int AddKey(string section, string key)
    {
        int s = Section(section);
        if (s < 0)
        {
            while (lines.Count > 0 && lines[lines.Count - 1].Trim().Length == 0) lines.RemoveAt(lines.Count - 1);
            lines.Add(""); lines.Add(section + ":"); s = lines.Count - 1; lines.Add("");
        }
        lines.Insert(s + 1, "  " + key + ":"); return s + 1;
    }
    static string Plain(string v)   // a yaml scalar without quotes and without a comment behind it
    {
        v = v.Trim();
        if (v.StartsWith("\"")) { Match m = Regex.Match(v, "^\"((?:\\\\.|[^\"\\\\])*)\""); if (m.Success) return Regex.Replace(m.Groups[1].Value, @"\\(.)", "$1"); }
        if (v.StartsWith("'")) { Match m = Regex.Match(v, "^'((?:''|[^'])*)'"); if (m.Success) return m.Value.Replace("''", "'"); }
        return v.StartsWith("#") ? "" : Regex.Replace(v, @"\s+#.*$", "").Trim();
    }
    static string Quote(string v) { return "\"" + v.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""; }
    static string After(string line) { return line.Substring(line.IndexOf(':') + 1); }

    public string Get(string section, string key, string def)
    {
        int i = Key(section, key); if (i < 0) return def;
        string v = Plain(After(lines[i])); return v.Length == 0 || v == "~" || v == "null" ? def : v;
    }
    public void Set(string section, string key, string value)
    {
        int i = Key(section, key); if (i < 0) i = AddKey(section, key);
        lines[i] = lines[i].Substring(0, lines[i].IndexOf(':') + 1) + " " + value;
    }
    // the lines under a key that belong to it
    IEnumerable<int> Block(int key)
    {
        int ind = lines[key].Length - lines[key].TrimStart().Length;
        for (int i = key + 1; i < lines.Count; i++)
        {
            string t = lines[i].TrimStart(); if (t.Length == 0 || t[0] == '#') continue;
            int n = lines[i].Length - t.Length;
            if (n > ind || (n == ind && t.StartsWith("- "))) yield return i; else yield break;
        }
    }
    public List<KeyValuePair<string, string>> GetItems(string section, string key, bool map)
    {
        var r = new List<KeyValuePair<string, string>>(); int k = Key(section, key); if (k < 0) return r;
        string inline = Plain(After(lines[k])); IEnumerable<string> raw = Block(k).Select(i => lines[i].Trim());
        if (inline.StartsWith("[") || inline.StartsWith("{")) raw = inline.Trim('[', ']', '{', '}').Split(',').Select(x => map ? x.Trim() : "- " + x.Trim());
        foreach (string t in raw)
        {
            if (!map) { if (t.StartsWith("- ") && Plain(t.Substring(2)).Length > 0) r.Add(new KeyValuePair<string, string>(Plain(t.Substring(2)), "")); continue; }
            Match m = Regex.Match(t, "^(\"(?:\\\\.|[^\"\\\\])*\"|'(?:''|[^'])*'|[^:]+):\\s+(.+)$");
            if (m.Success) r.Add(new KeyValuePair<string, string>(Plain(m.Groups[1].Value), Plain(m.Groups[2].Value)));
        }
        return r;
    }
    public void SetItems(string section, string key, bool map, List<KeyValuePair<string, string>> items)
    {
        int k = Key(section, key); if (k < 0) k = AddKey(section, key);
        foreach (int i in Block(k).Reverse().ToList()) lines.RemoveAt(i);
        lines[k] = lines[k].Substring(0, lines[k].IndexOf(':') + 1);
        lines.InsertRange(k + 1, items.Select(x => map ? "    " + Quote(x.Key) + ": " + Quote(x.Value) : "    - " + Quote(x.Key)));
    }
}

// ---------- the running Voicemeeter ----------
static class Vm
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern IntPtr LoadLibrary(string f);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)] static extern IntPtr GetProcAddress(IntPtr h, string n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint msg, IntPtr w, ref RECT l, uint flags, uint ms, out IntPtr res);
    [DllImport("user32.dll")] static extern IntPtr GetWindowDpiAwarenessContext(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] static extern bool GetWindowPlacement(IntPtr h, ref PLACE p);
    [DllImport("user32.dll")] static extern bool SetWindowPlacement(IntPtr h, ref PLACE p);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct PLACE { public int Len, Flags, Show, MinX, MinY, MaxX, MaxY; public RECT Normal; }
    static PLACE Placement(IntPtr h) { var p = new PLACE { Len = Marshal.SizeOf(typeof(PLACE)) }; GetWindowPlacement(h, ref p); return p; }
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Call0();
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int CallF([MarshalAs(UnmanagedType.LPStr)] string n, float v);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int CallS([MarshalAs(UnmanagedType.LPStr)] string n, [MarshalAs(UnmanagedType.LPWStr)] string v);

    const string WindowClass = "VBCABLE0Voicemeeter0MainWindow0";
    static readonly Regex ExeName = new Regex("^voicemeeter(8x64|8)?(_vmchroma)?$", RegexOptions.IgnoreCase);
    static IntPtr lib; static readonly object gate = new object();

    public static Process Running() { return Process.GetProcesses().FirstOrDefault(p => ExeName.IsMatch(p.ProcessName)); }
    static T Fn<T>(string name) where T : class
    {
        IntPtr p = GetProcAddress(lib, name); if (p == IntPtr.Zero) throw new Exception("This Voicemeeter version is too old for this.");
        return Marshal.GetDelegateForFunctionPointer(p, typeof(T)) as T;
    }
    // number (text == null) or text command, sent to the running Voicemeeter
    public static void Command(string dir, string name, float num, string text)
    {
        lock (gate)
        {
            if (lib == IntPtr.Zero) lib = LoadLibrary(Path.Combine(dir ?? "", IntPtr.Size == 8 ? "VoicemeeterRemote64.dll" : "VoicemeeterRemote.dll"));
            if (lib == IntPtr.Zero) throw new Exception("VoicemeeterRemote was not found in the Voicemeeter folder.");
            int login = Fn<Call0>("VBVMR_Login")();
            if (login < 0) throw new Exception("Could not connect to Voicemeeter.");
            try
            {
                if (login == 1) throw new Exception("Voicemeeter is not running.");
                Fn<Call0>("VBVMR_IsParametersDirty")(); Thread.Sleep(80);
                int r = text != null ? Fn<CallS>("VBVMR_SetParameterStringW")(name, text) : Fn<CallF>("VBVMR_SetParameterFloat")(name, num);
                if (r != 0) throw new Exception("Voicemeeter did not accept the command (" + r + ").");
                Thread.Sleep(300);   // let it arrive before logging out
            }
            finally { Fn<Call0>("VBVMR_Logout")(); }
        }
    }
    // the themed copy of an exe when there is one, so the theme stays on
    public static string Themed(string exe)
    {
        if (string.IsNullOrWhiteSpace(exe)) return exe;
        if (exe.IndexOf("_vmchroma", StringComparison.OrdinalIgnoreCase) >= 0) return exe;
        string c = Regex.Replace(exe, @"\.exe$", "_vmchroma.exe", RegexOptions.IgnoreCase);
        return File.Exists(c) ? c : exe;
    }
    public static void Start(string exe)
    {
        string target = Themed(exe);
        Process.Start(new ProcessStartInfo(target) { WorkingDirectory = Path.GetDirectoryName(target), UseShellExecute = true });
    }
    // closes Voicemeeter the normal way (it saves its settings), then opens it again
    public static void Restart(string dir)
    {
        Process p = Running(); if (p == null) throw new Exception("Voicemeeter is not running.");
        string exe; try { exe = p.MainModule.FileName; } catch { exe = Path.Combine(dir, p.ProcessName + ".exe"); }
        Command(dir, "Command.Shutdown", 1, null);
        for (int i = 0; i < 100 && Running() != null; i++) Thread.Sleep(100);
        if (Running() != null) throw new Exception("Voicemeeter did not close. Close it yourself and open it again.");
        Thread.Sleep(700); Start(Themed(exe));
    }

    // ---------- window size (only the themed copy can be resized, 50% to 100%) ----------
    static readonly string[] Editions = { "Potato" };
    static Size Full(string ed) { return new Size(1645, 770); }
    static string EditionOf(Process p) { return "Potato"; }
    static IntPtr Window(out string edition)
    {
        edition = null; IntPtr h = FindWindow(WindowClass, null); if (h == IntPtr.Zero) return h;
        uint pid; GetWindowThreadProcessId(h, out pid);
        try
        {
            using (var p = Process.GetProcessById((int)pid))
            {
                if (!p.ProcessName.EndsWith("_vmchroma", StringComparison.OrdinalIgnoreCase)) return IntPtr.Zero;
                edition = EditionOf(p); return h;
            }
        }
        catch { return IntPtr.Zero; }
    }
    // measure in the same units as Voicemeeter's own window, whatever the Windows display scale is
    static IntPtr Dpi(IntPtr h) { try { return SetThreadDpiAwarenessContext(GetWindowDpiAwarenessContext(h)); } catch (EntryPointNotFoundException) { return IntPtr.Zero; } }
    static void DpiBack(IntPtr c) { if (c != IntPtr.Zero) SetThreadDpiAwarenessContext(c); }

    public static int SizePercent()
    {
        string ed; IntPtr h = Window(out ed);
        if (h != IntPtr.Zero)
        {
            IntPtr c = Dpi(h); RECT r; if (IsIconic(h)) r = Placement(h).Normal; else GetWindowRect(h, out r); DpiBack(c);
            return (int)Math.Round(100.0 * (r.R - r.L) / Full(ed).Width);
        }
        foreach (string e in Editions)
            using (var k = Registry.CurrentUser.OpenSubKey(@"VB-Audio\VMChroma\" + e))
                if (k != null && k.GetValue("window_size_width") is int) return (int)Math.Round(100.0 * (int)k.GetValue("window_size_width") / Full(e).Width);
        return 100;
    }
    // true = the open window changed now; false = it will be this size the next time Voicemeeter opens
    public static bool SetSizePercent(int pct)
    {
        foreach (string e in Editions)
            using (var k = Registry.CurrentUser.CreateSubKey(@"VB-Audio\VMChroma\" + e))
            {
                k.SetValue("window_size_width", Full(e).Width * pct / 100, RegistryValueKind.DWord);
                k.SetValue("window_size_height", Full(e).Height * pct / 100, RegistryValueKind.DWord);
            }
        string ed; IntPtr h = Window(out ed); if (h == IntPtr.Zero) return false;
        IntPtr c = Dpi(h);
        try
        {
            bool min = IsIconic(h); PLACE pl = Placement(h);
            RECT r; IntPtr res; if (min) r = pl.Normal; else GetWindowRect(h, out r); int w = Full(ed).Width * pct / 100, ht = Full(ed).Height * pct / 100;
            r.R = r.L + w; r.B = r.T + ht;
            SendMessageTimeout(h, 0x0214, (IntPtr)8, ref r, 2, 1500, out res);   // WM_SIZING from the corner: the same as dragging it by hand
            if (min) { pl.Normal.R = pl.Normal.L + w; pl.Normal.B = pl.Normal.T + ht; pl.Show = 7; return SetWindowPlacement(h, ref pl); }   // stays minimized, opens at the new size
            return SetWindowPos(h, IntPtr.Zero, 0, 0, w, ht, 0x0002 | 0x0004 | 0x0010);   // no move, no z-order, no activate
        }
        finally { DpiBack(c); }
    }
}

// ---------- converted C++ logic: discover, process, backup, patch ----------
static class VmSkipPopup
{
    const string TargetVersion = "3.1.3.0";
    const string DialogClass = "#32770";
    const string DialogTitle = "About / Registration info...";
    const int SW_HIDE = 0;
    const uint WM_CLOSE = 0x0010;

    struct PatchSite
    {
        public uint Rva;
        public byte[] Bytes;
        public PatchSite(uint rva, byte[] bytes) { Rva = rva; Bytes = bytes; }
    }

    static readonly byte[] Nop2 = { 0x90, 0x90 };
    static readonly byte[] Nop6 = { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 };
    static readonly byte[] MovEax1 = { 0xB8, 0x01, 0x00, 0x00, 0x00 };

    // Potato 3.1.3.0 sites
    static readonly PatchSite[] Sites64 =
    {
        new PatchSite(0x229CC, Nop2),
        new PatchSite(0x229D1, Nop2),
        new PatchSite(0x229E0, MovEax1),
        new PatchSite(0x229EC, Nop2),
    };

    static readonly PatchSite[] Sites32 =
    {
        new PatchSite(0x2713E, Nop6),
        new PatchSite(0x27147, Nop6),
        new PatchSite(0x27165, Nop2),
        new PatchSite(0x27173, Nop2),
    };

    [StructLayout(LayoutKind.Sequential)]
    struct STARTUPINFO
    {
        public int cb;
        public string lpReserved;
        public string lpDesktop;
        public string lpTitle;
        public int dwX, dwY, dwXSize, dwYSize;
        public int dwXCountChars, dwYCountChars, dwFillAttribute;
        public int dwFlags;
        public short wShowWindow;
        public short cbReserved2;
        public IntPtr lpReserved2;
        public IntPtr hStdInput, hStdOutput, hStdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROCESS_INFORMATION
    {
        public IntPtr hProcess, hThread;
        public int dwProcessId, dwThreadId;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PROCESS_BASIC_INFORMATION
    {
        public IntPtr Reserved1;
        public IntPtr PebBaseAddress;
        public IntPtr Reserved2_0;
        public IntPtr Reserved2_1;
        public IntPtr UniqueProcessId;
        public IntPtr InheritedFromUniqueProcessId;
    }

    const uint CREATE_SUSPENDED = 0x00000004;
    const uint PROCESS_ALL_ACCESS = 0x001F0FFF;
    const uint PAGE_EXECUTE_READWRITE = 0x40;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CreateProcess(
        string lpApplicationName, string lpCommandLine, IntPtr lpProcessAttributes,
        IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags,
        IntPtr lpEnvironment, string lpCurrentDirectory, ref STARTUPINFO lpStartupInfo,
        out PROCESS_INFORMATION lpProcessInformation);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, out ulong lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern uint ResumeThread(IntPtr hThread);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool CloseHandle(IntPtr hObject);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("ntdll.dll")]
    static extern int NtQueryInformationProcess(
        IntPtr processHandle, int processInformationClass, ref PROCESS_BASIC_INFORMATION processInformation,
        int processInformationLength, out int returnLength);

    public static bool IsElevated()
    {
        using (var id = WindowsIdentity.GetCurrent())
        {
            var p = new WindowsPrincipal(id);
            return p.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }

    public static List<string> FindInstalls()
    {
        var result = new List<string>();
        string[] orderedRelPaths =
        {
            @"Program Files (x86)\VB\Voicemeeter\voicemeeter8x64_vmchroma.exe",
            @"Program Files\VB\Voicemeeter\voicemeeter8x64_vmchroma.exe",
            @"Program Files (x86)\VB\Voicemeeter\voicemeeter8_vmchroma.exe",
            @"Program Files\VB\Voicemeeter\voicemeeter8_vmchroma.exe",
            @"Program Files (x86)\VB\Voicemeeter\voicemeeter8x64.exe",
            @"Program Files\VB\Voicemeeter\voicemeeter8x64.exe",
            @"Program Files (x86)\VB\Voicemeeter\voicemeeter8.exe",
            @"Program Files\VB\Voicemeeter\voicemeeter8.exe",
        };

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (drive.DriveType != DriveType.Fixed || !drive.IsReady) continue;
            foreach (var rel in orderedRelPaths)
            {
                string full = Path.Combine(drive.RootDirectory.FullName, rel);
                if (!File.Exists(full)) continue;
                string preferred = Vm.Themed(full);
                if (!result.Contains(preferred, StringComparer.OrdinalIgnoreCase))
                    result.Add(preferred);
            }
        }
        return result;
    }

    public static void KillVoicemeeter()
    {
        int currentPid = Process.GetCurrentProcess().Id;
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                if (p.Id == currentPid) continue;
                if (p.ProcessName.StartsWith("voicemeeter", StringComparison.OrdinalIgnoreCase))
                {
                    p.Kill();
                    p.WaitForExit(3000);
                }
            }
            catch { }
        }
    }

    static string BackupPath(string exe)
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string dir = Path.Combine(localAppData, "VoiceMeeterActivator");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, Path.GetFileName(exe) + ".orig");
    }

    public static void BackupOriginal(string exe)
    {
        string copy = BackupPath(exe);
        if (!File.Exists(copy) && File.Exists(exe))
            File.Copy(exe, copy, false);
    }

    public static bool RestoreOriginal(string exe)
    {
        string copy = BackupPath(exe);
        if (!File.Exists(copy)) return false;
        File.Copy(copy, exe, true);
        return true;
    }

    // converts an RVA to a raw file offset inside a PE executable
    static bool TryRvaToOffset(byte[] data, uint rva, out int offset)
    {
        offset = 0;
        if (data == null || data.Length < 0x40) return false;
        if (data[0] != (byte)'M' || data[1] != (byte)'Z') return false;
        int peHeader = BitConverter.ToInt32(data, 0x3C);
        if (peHeader < 0 || peHeader + 24 > data.Length) return false;
        if (data[peHeader] != (byte)'P' || data[peHeader + 1] != (byte)'E' || data[peHeader + 2] != 0 || data[peHeader + 3] != 0)
            return false;

        int numSections = BitConverter.ToUInt16(data, peHeader + 6);
        int optHeaderSize = BitConverter.ToUInt16(data, peHeader + 20);
        int sectionTable = peHeader + 24 + optHeaderSize;
        if (sectionTable + numSections * 40 > data.Length) return false;

        for (int i = 0; i < numSections; i++)
        {
            int sec = sectionTable + i * 40;
            uint vSize = BitConverter.ToUInt32(data, sec + 8);
            uint vAddr = BitConverter.ToUInt32(data, sec + 12);
            uint rawSize = BitConverter.ToUInt32(data, sec + 16);
            uint rawPtr = BitConverter.ToUInt32(data, sec + 20);
            uint span = Math.Max(vSize, rawSize);
            if (rva >= vAddr && rva < vAddr + span)
            {
                long filePos = (long)rawPtr + (rva - vAddr);
                if (filePos < 0 || filePos > long.MaxValue) return false;
                long endPos = filePos;
                offset = (int)filePos;
                return offset >= 0 && endPos <= data.Length;
            }
        }
        return false;
    }

    static bool TryPatchFileOnDisk(string targetExe, PatchSite[] sites)
    {
        try
        {
            byte[] data = File.ReadAllBytes(targetExe);
            var resolved = new List<KeyValuePair<int, byte[]>>();
            foreach (var site in sites)
            {
                int off;
                if (!TryRvaToOffset(data, site.Rva, out off)) return false;
                if (off < 0 || off + site.Bytes.Length > data.Length) return false;
                resolved.Add(new KeyValuePair<int, byte[]>(off, site.Bytes));
            }
            foreach (var kv in resolved)
                Buffer.BlockCopy(kv.Value, 0, data, kv.Key, kv.Value.Length);
            File.WriteAllBytes(targetExe, data);
            return true;
        }
        catch { return false; }
    }

    static ulong GetImageBase(IntPtr hProcess)
    {
        var pbi = new PROCESS_BASIC_INFORMATION();
        int len;
        if (NtQueryInformationProcess(hProcess, 0, ref pbi, Marshal.SizeOf(pbi), out len) != 0)
            return 0;

        IntPtr pebOffset = IntPtr.Add(pbi.PebBaseAddress, IntPtr.Size == 8 ? 0x10 : 0x08);
        ulong baseAddr;
        IntPtr read;
        if (!ReadProcessMemory(hProcess, pebOffset, out baseAddr, IntPtr.Size, out read))
            return 0;

        return IntPtr.Size == 8 ? baseAddr : (baseAddr & 0xFFFFFFFFUL);
    }

    static void DismissMatchingDialogs(HashSet<uint> targetPids)
    {
        IntPtr direct = FindWindow(DialogClass, DialogTitle);
        if (direct != IntPtr.Zero)
        {
            ShowWindow(direct, SW_HIDE);
            PostMessage(direct, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }

        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd)) return true;
            uint pid;
            GetWindowThreadProcessId(hWnd, out pid);
            if (!targetPids.Contains(pid)) return true;

            var cls = new StringBuilder(128);
            var title = new StringBuilder(256);
            GetClassName(hWnd, cls, cls.Capacity);
            GetWindowText(hWnd, title, title.Capacity);

            string c = cls.ToString();
            string t = title.ToString();
            if (c == DialogClass || t.IndexOf("Registration", StringComparison.OrdinalIgnoreCase) >= 0 || t.IndexOf("About", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowWindow(hWnd, SW_HIDE);
                PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }
            return true;
        }, IntPtr.Zero);
    }

    static void WatchAndDismissPopup(int timeoutMs = 30000)
    {
        var targetPids = new HashSet<uint>(
            Process.GetProcesses()
                .Where(p => p.ProcessName.StartsWith("voicemeeter", StringComparison.OrdinalIgnoreCase))
                .Select(p => (uint)p.Id)
        );

        Task.Run(() =>
        {
            int deadline = Environment.TickCount + timeoutMs;
            while (Environment.TickCount < deadline)
            {
                foreach (var p in Process.GetProcesses().Where(pr => pr.ProcessName.StartsWith("voicemeeter", StringComparison.OrdinalIgnoreCase)))
                    targetPids.Add((uint)p.Id);

                DismissMatchingDialogs(targetPids);
                Thread.Sleep(100);
            }
        });
    }

    public static bool LaunchPatched(string exe)
    {
        string target = Vm.Themed(exe);
        var info = FileVersionInfo.GetVersionInfo(target);
        if (info.FileVersion != TargetVersion) return false;

        var si = new STARTUPINFO { cb = Marshal.SizeOf(typeof(STARTUPINFO)) };
        PROCESS_INFORMATION pi;
        string cmd = "\"" + target + "\"";
        string dir = Path.GetDirectoryName(target);

        if (!CreateProcess(target, cmd, IntPtr.Zero, IntPtr.Zero, false, CREATE_SUSPENDED, IntPtr.Zero, dir, ref si, out pi))
            return false;

        IntPtr hProc = OpenProcess(PROCESS_ALL_ACCESS, false, pi.dwProcessId);
        ulong baseAddr = hProc != IntPtr.Zero ? GetImageBase(hProc) : 0;
        if (baseAddr == 0)
        {
            TerminateProcess(pi.hProcess, 0);
            CloseHandle(pi.hThread);
            CloseHandle(pi.hProcess);
            if (hProc != IntPtr.Zero) CloseHandle(hProc);
            return false;
        }

        PatchSite[] sites = target.IndexOf("8x64", StringComparison.OrdinalIgnoreCase) >= 0 ? Sites64 : Sites32;
        foreach (var site in sites)
        {
            IntPtr targetAddr = new IntPtr(unchecked((long)(baseAddr + site.Rva)));
            uint oldProtect;
            VirtualProtectEx(hProc, targetAddr, (UIntPtr)site.Bytes.Length, PAGE_EXECUTE_READWRITE, out oldProtect);
            IntPtr written;
            WriteProcessMemory(hProc, targetAddr, site.Bytes, site.Bytes.Length, out written);
            VirtualProtectEx(hProc, targetAddr, (UIntPtr)site.Bytes.Length, oldProtect, out oldProtect);
        }

        ResumeThread(pi.hThread);
        CloseHandle(pi.hThread);
        CloseHandle(pi.hProcess);
        if (hProc != IntPtr.Zero) CloseHandle(hProc);
        WatchAndDismissPopup();
        return true;
    }

    public static bool LaunchNormal(string exe, bool dismissPopup)
    {
        string target = Vm.Themed(exe);
        var si = new STARTUPINFO { cb = Marshal.SizeOf(typeof(STARTUPINFO)) };
        PROCESS_INFORMATION pi;
        string cmd = "\"" + target + "\"";
        string dir = Path.GetDirectoryName(target);

        if (!CreateProcess(target, cmd, IntPtr.Zero, IntPtr.Zero, false, 0, IntPtr.Zero, dir, ref si, out pi))
            return false;

        CloseHandle(pi.hThread);
        CloseHandle(pi.hProcess);
        if (dismissPopup) WatchAndDismissPopup();
        return true;
    }

    public static void ApplyState(bool enabled)
    {
        var installs = FindInstalls();
        if (installs.Count == 0) return;

        KillVoicemeeter();
        Thread.Sleep(1500);

        foreach (var exe in installs)
        {
            string target = Vm.Themed(exe);
            if (enabled)
            {
                BackupOriginal(target);
                var info = FileVersionInfo.GetVersionInfo(target);
                PatchSite[] sites = target.IndexOf("8x64", StringComparison.OrdinalIgnoreCase) >= 0 ? Sites64 : Sites32;
                bool diskPatched = info.FileVersion == TargetVersion && TryPatchFileOnDisk(target, sites);
                if (!diskPatched && !LaunchPatched(target))
                    LaunchNormal(target, true);
                else if (diskPatched)
                    LaunchNormal(target, false);
            }
            else
            {
                RestoreOriginal(target);
                LaunchNormal(target, false);
            }
        }
    }
}

// ---------- controls ----------
class CardBox : Panel
{
    public string Head;
    public CardBox() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true); BackColor = UI.Card; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 12))
        {
            using (var br = new SolidBrush(UI.Card)) g.FillPath(br, p);
            using (var pen = new Pen(UI.Alpha(UI.Line, 150), 1f)) g.DrawPath(pen, p);
        }
        using (var f = new Font("Segoe UI Semibold", 11.5f)) TextRenderer.DrawText(g, L.T(Head), f, new Rectangle(13, 12, Width - 26, 26), UI.Text, UI.Plain);
    }
}

// small outlined tag behind a title, the look of the red caution box in soft yellow (or blue)
class Badge : Control
{
    public Color Accent = UI.Gold;
    public Color TextTone = Color.FromArgb(245, 216, 150);
    public Badge() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true); Font = new Font("Segoe UI Semibold", 7.5f); Size = new Size(36, 17); }
    public void FitText(string text)
    {
        Text = text ?? "";
        int w = Math.Max(36, TextRenderer.MeasureText(Text, Font, new Size(400, 17), TextFormatFlags.NoPrefix).Width + 10);
        Size = new Size(w, 17);
        Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 5))
        {
            using (var br = new SolidBrush(UI.Alpha(Accent, 30))) g.FillPath(br, p);
            using (var pen = new Pen(UI.Alpha(Accent, 150), 1.1f)) g.DrawPath(pen, p);
        }
        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height - 1), TextTone, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
    }
}

class Switch : Smooth
{
    public bool On; float pos; public event Action Changed;
    readonly System.Windows.Forms.Timer slide = new System.Windows.Forms.Timer { Interval = 15 };
    public Switch()
    {
        Size = new Size(46, 26);
        slide.Tick += (s, e) => { float t = On ? 1 : 0; pos += (t - pos) * 0.3f; if (Math.Abs(t - pos) < 0.01f) { pos = t; slide.Stop(); } Invalidate(); };
    }
    public void Set(bool v) { On = v; pos = v ? 1 : 0; Invalidate(); }
    protected override void OnMouseClick(MouseEventArgs e) { On = !On; slide.Start(); if (Changed != null) Changed(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        Color col = UI.Mix(UI.Line, UI.Red, pos); if (!Enabled) col = UI.Mix(col, UI.Card, 0.6f);
        using (var p = UI.Round(new RectangleF(1, 1, Width - 3, Height - 3), (Height - 3) / 2f))
        using (var br = new SolidBrush(UI.Mix(col, Color.White, hover * 0.1f))) g.FillPath(br, p);
        float d = Height - 9; using (var br = new SolidBrush(Enabled ? Color.White : UI.Muted)) g.FillEllipse(br, 4 + pos * (Width - d - 9), 4, d, d);
    }
    protected override void Dispose(bool d) { if (d) slide.Dispose(); base.Dispose(d); }
}

// a row of choices, one is on
class Choice : Smooth
{
    public string[] Items = new string[0]; public int Selected = -1; public event Action Changed; int hot = -1;
    int At(int x) { return Math.Max(0, Math.Min(Items.Length - 1, x * Items.Length / Math.Max(1, Width))); }
    protected override void OnMouseMove(MouseEventArgs e) { int i = At(e.X); if (i != hot) { hot = i; Invalidate(); } base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { hot = -1; base.OnMouseLeave(e); }
    protected override void OnMouseClick(MouseEventArgs e) { Selected = At(e.X); Invalidate(); if (Changed != null) Changed(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        using (var p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 8)) using (var br = new SolidBrush(UI.Bg)) g.FillPath(br, p);
        float w = (Width - 6) / (float)Items.Length;
        for (int i = 0; i < Items.Length; i++)
        {
            var r = new RectangleF(3 + i * w, 3, w - 1, Height - 7);
            if (i == Selected) using (var p = UI.Round(r, 6)) using (var br = new SolidBrush(Enabled ? UI.Red : UI.Line)) g.FillPath(br, p);
            TextRenderer.DrawText(g, L.T(Items[i]), Font, Rectangle.Round(r), !Enabled ? UI.Line : i == Selected ? Color.White : i == hot ? UI.Text : UI.Muted,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        }
    }
}

class Slider : Smooth
{
    public decimal Min, Max, Step, Value; public string Unit = ""; public event Action Changed; bool drag; decimal start;
    float Track { get { return Width - 70; } }
    void Follow(int x)
    {
        decimal v = Min + (decimal)Math.Max(0f, Math.Min(1f, (x - 9) / Math.Max(1f, Track - 18))) * (Max - Min);
        Value = Math.Max(Min, Math.Min(Max, Math.Round(v / Step) * Step)); Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left && e.X <= Track + 6) { start = Value; drag = true; Follow(e.X); } }
    protected override void OnMouseMove(MouseEventArgs e) { if (drag) Follow(e.X); base.OnMouseMove(e); }
    protected override void OnMouseUp(MouseEventArgs e) { if (drag) { drag = false; if (Value != start && Changed != null) Changed(); } }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        float t = (float)Math.Max(0m, Math.Min(1m, (Value - Min) / (Max - Min))), cy = Height / 2f, x = 9 + t * (Track - 18);
        Color col = Enabled ? UI.Red : UI.Line;
        using (var pen = new Pen(UI.Line, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, 9, cy, Track - 9, cy);
        if (t > 0) using (var pen = new Pen(col, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, 9, cy, x, cy);
        using (var br = new SolidBrush(Enabled ? Color.White : UI.Muted)) g.FillEllipse(br, x - 7 - hover, cy - 7 - hover, 14 + 2 * hover, 14 + 2 * hover);
        TextRenderer.DrawText(g, Value.ToString("0.0", CultureInfo.InvariantCulture) + Unit, Font, new Rectangle((int)Track, 0, Width - (int)Track, Height),
                              Enabled ? UI.Text : UI.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}

// plays a GIF that is built into the exe at its real speed (a PictureBox skips to 20 pictures a second)
class GifBox : Control
{
    readonly List<Bitmap> frames = new List<Bitmap>(); readonly List<int> ends = new List<int>(); int at;
    readonly Stopwatch clock = new Stopwatch(); readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer { Interval = 15 };
    public GifBox(string resource)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        using (var s = typeof(GifBox).Assembly.GetManifestResourceStream(resource))
        {
            if (s == null) return;
            using (var g = Image.FromStream(s))
            {
                var d = new FrameDimension(g.FrameDimensionsList[0]); byte[] delay = g.GetPropertyItem(0x5100).Value; int end = 0;
                for (int i = 0; i < g.GetFrameCount(d); i++) { g.SelectActiveFrame(d, i); frames.Add(new Bitmap(g)); ends.Add(end += 10 * BitConverter.ToInt32(delay, i * 4)); }
                Size = g.Size;
            }
        }
        tick.Tick += (s, e) => { long t = clock.ElapsedMilliseconds % ends[ends.Count - 1]; int i = ends.FindIndex(x => t < x); if (i != at) { at = i; Invalidate(); } };
    }
    protected override void OnVisibleChanged(EventArgs e)   // only runs while you can see it
    {
        base.OnVisibleChanged(e); if (frames.Count < 2) return;
        if (Visible) { clock.Restart(); tick.Start(); } else tick.Stop();
    }
    protected override void OnPaint(PaintEventArgs e) { if (frames.Count > 0) e.Graphics.DrawImageUnscaled(frames[at], 0, 0); }
    protected override void Dispose(bool d) { if (d) { tick.Dispose(); foreach (var f in frames) f.Dispose(); frames.Clear(); } base.Dispose(d); }
}

// list of apps to hide, or of apps with their own name
class AppsDialog : Form
{
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
    public readonly List<KeyValuePair<string, string>> Items; readonly ListBox list; readonly ComboBox app; readonly TextBox name; readonly bool map;
    public AppsDialog(bool names, List<KeyValuePair<string, string>> items)
    {
        map = names; Items = items.ToList();
        Text = L.T(names ? "Rename apps" : "Hide apps"); BackColor = UI.Bg; ForeColor = UI.Text; Font = new Font("Segoe UI", 10f);
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false; ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(480, 400);
        Controls.Add(new TLabel { Text = names ? "Pick an app, then type the name VoiceMeeter shows for it." : "These apps will not show up on the virtual input strips.", Location = new Point(15, 14), Size = new Size(450, 22), ForeColor = UI.Muted });
        app = new ComboBox { Location = new Point(18, 46), Size = new Size(names ? 180 : 350, 28), FlatStyle = FlatStyle.Flat, BackColor = UI.CardHi, ForeColor = UI.Text };
        foreach (string n in Process.GetProcesses().Where(p => p.MainWindowHandle != IntPtr.Zero).Select(p => p.ProcessName + ".exe").Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x)) app.Items.Add(n);
        name = new TextBox { Location = new Point(206, 46), Size = new Size(162, 27), BackColor = UI.CardHi, ForeColor = UI.Text, BorderStyle = BorderStyle.FixedSingle, Visible = names, MaxLength = 60 };
        var add = new RoundButton { Text = "Add", Location = new Point(378, 43), Size = new Size(84, 32), Fill = UI.Blue, Radius = 8 }; add.Click += (s, e) => AddItem();
        list = new ListBox { Location = new Point(18, 88), Size = new Size(444, 240), BackColor = UI.Card, ForeColor = UI.Text, BorderStyle = BorderStyle.None, IntegralHeight = false, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30 };
        list.DrawItem += (s, e) =>
        {
            if (e.Index < 0) return; bool on = (e.State & DrawItemState.Selected) != 0;
            using (var br = new SolidBrush(on ? UI.CardHi : UI.Card)) e.Graphics.FillRectangle(br, e.Bounds);
            TextRenderer.DrawText(e.Graphics, list.Items[e.Index].ToString(), Font, new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height), UI.Text,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        };
        var del = new RoundButton { Text = "Remove", Location = new Point(18, 346), Size = new Size(110, 38), Fill = UI.Bg, Border = UI.Line };
        del.Click += (s, e) => { if (list.SelectedIndex >= 0) { Items.RemoveAt(list.SelectedIndex); Fill(); } };
        var no = new RoundButton { Text = "Cancel", Location = new Point(232, 346), Size = new Size(110, 38), Fill = UI.Bg, Border = UI.Line }; no.Click += (s, e) => DialogResult = DialogResult.Cancel;
        var ok = new RoundButton { Text = "Save", Location = new Point(352, 346), Size = new Size(110, 38), Fill = UI.Red };
        ok.Click += (s, e) => { if (app.Text.Trim().Length == 0 || AddItem()) DialogResult = DialogResult.OK; };
        Controls.AddRange(new Control[] { app, name, add, list, del, no, ok }); Fill();
    }
    bool AddItem()
    {
        string a = Regex.Replace(app.Text.Trim().Trim('"'), @"^.*[\\/]", ""), n = name.Text.Trim();
        if (a.Length == 0) { app.Focus(); return false; }
        if (!a.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) a += ".exe";
        if (map && n.Length == 0) { name.Focus(); return false; }
        Items.RemoveAll(x => x.Key.Equals(a, StringComparison.OrdinalIgnoreCase)); Items.Add(new KeyValuePair<string, string>(a, map ? n : ""));
        app.Text = ""; name.Text = ""; Fill(); return true;
    }
    void Fill() { list.Items.Clear(); foreach (var i in Items) list.Items.Add(map ? i.Key + "   →   " + i.Value : i.Key); }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try { int on = 1; DwmSetWindowAttribute(Handle, 20, ref on, 4); int cap = UI.Bg.R | (UI.Bg.G << 8) | (UI.Bg.B << 16); DwmSetWindowAttribute(Handle, 35, ref cap, 4); } catch { }
    }
}

// ---------- the tab ----------
partial class MainForm
{
// ===================== OTHER SETTING: اكتب الأسماء هنا =====================
//                                    إنجليزي                                   عربي
static readonly string[] OtherName   = { "Skip Donation & Registration",     "تخطي إشعار التبرع والتسجيل" }; // العنوان
static readonly string[] OtherNote   = { "Potato only · tested on v3.1.3.0", "لإصدار Potato فقط · مجرّب على v3.1.3.0" }; // السطر الصغير تحت العنوان
static readonly string[] OtherBadge  = { "v3.1.3.0",                         "v3.1.3.0" };                   // نص الإطار بجانب العنوان
static readonly string[] OtherCardTag = { "Potato",                          "Potato" };                     // نص الإطار الأزرق بجانب Other setting

    void OtherSwitchChanged(bool on)
    {
        try
        {
            Directory.CreateDirectory(Settings);
            File.WriteAllText(OtherFile, on ? "on" : "off");
            VmSkipPopup.ApplyState(on);
            Say(on ? "تم تفعيل التخطي وتثبيته وتشغيل Voicemeeter مع بقاء BR4A شغالاً." : "تم إيقاف التخطي واستعادة الوضع الطبيعي مع بقاء BR4A شغالاً.", UI.Green);
        }
        catch (Exception ex)
        {
            App.Log(ex);
            Say("تعذر تطبيق الإعداد: " + ex.Message, UI.Red);
        }
    }
    // ===========================================================================

    static string Mine(string[] s) { return s[L.Ar ? 1 : 0]; }
    string OtherFile { get { return Path.Combine(Settings, "other_setting.txt"); } }   // keeps the switch; off until someone turns it on
    bool OtherOn() { try { return File.Exists(OtherFile) && File.ReadAllText(OtherFile).Trim().Equals("on", StringComparison.OrdinalIgnoreCase); } catch { return false; } }
    void BuildOther(Control card, Font font)
    {
        var cardBadge = new Badge { Accent = UI.Blue, TextTone = Color.FromArgb(170, 214, 255) };
        cardBadge.FitText(Mine(OtherCardTag));
        int headW = TextRenderer.MeasureText(L.T(card is CardBox ? ((CardBox)card).Head : "Other setting"), new Font("Segoe UI Semibold", 11.5f), new Size(400, 26), UI.Plain).Width;
        cardBadge.Location = new Point(13 + headW + 8, 16);
        card.Controls.Add(cardBadge);
        cardBadge.BringToFront();

        bool savedOn = OtherOn();
        var sw = new Switch(); sw.Set(savedOn);
        Label title = Row(card, 36, Mine(OtherName), Mine(OtherNote), sw);
        var badge = new Badge();
        badge.FitText(Mine(OtherBadge));
        badge.Location = new Point(title.Left + title.PreferredWidth + 6, title.Top + 2);
        card.Controls.Add(badge);
        badge.BringToFront();

        sw.Changed += () =>
        {
            OtherSwitchChanged(sw.On);
            vmChanged = true; btnVmRestart.Enabled = true;
        };
    }

    static readonly int[] Sizes = { 50, 60, 75, 90, 100 }, Meter = { 66, 33, 16 }, Quality = { 3, 4, 5, 6 };
    Panel page; RoundButton btnVmRestart, btnDefaults, bHide, bNames; Choice cSize, cMeter, cText; Switch sSize, sPos, sApp; Slider wheel, wheelShift;
    bool vmChanged, vmBusy;
    string CfgFile { get { return Path.Combine(VmDocs, "vmchroma.yaml"); } }

    void BuildSettings()
    {
        var small = new Font("Segoe UI Semibold", 9f); var mid = new Font("Segoe UI Semibold", 10f);
        page = new Panel { Location = new Point(14, 100), Size = new Size(986, 500), BackColor = UI.Bg, Visible = false };
        int x = 8;
        foreach (var q in new[] {
            new { T = "Restart audio", S = "Fixes crackling or no sound", C = UI.Red, A = new Action(RestartAudio) },
            new { T = "Open VoiceMeeter", S = "Bring its window to the front", C = UI.Blue, A = new Action(OpenVm) },
            new { T = "Back up settings", S = "Save your setup to a file", C = UI.Green, A = new Action(BackupVm) },
            new { T = "Load a backup", S = "Bring your setup back", C = UI.Gold, A = new Action(LoadVm) } })
        {
            var b = new RoundButton { Text = q.T, Sub = q.S, Location = new Point(x, 6), Size = new Size(234, 54), Fill = UI.Bg, Border = q.C, Font = mid }; var act = q.A;
            b.Click += (s, e) => act(); page.Controls.Add(b); x += 245;
        }
        var left = new CardBox { Head = "Window and look", Location = new Point(8, 76), Size = new Size(479, 416) };
        var right = new CardBox { Head = "Mouse wheel and apps", Location = new Point(498, 76), Size = new Size(479, 306) };
        var other = new CardBox { Head = "Other setting", Location = new Point(498, 392), Size = new Size(479, 100) };
        page.Controls.AddRange(new Control[] { left, right, other }); BuildOther(other, small);

        cSize = new Choice { Items = Sizes.Select(v => v + "%").ToArray(), Size = new Size(250, 32), Font = small };
        sSize = new Switch(); sPos = new Switch();
        cText = new Choice { Items = new[] { "Sharp", "Smooth", "Clear", "Best" }, Size = new Size(250, 32), Font = small };
        cMeter = new Choice { Items = new[] { "15 fps", "30 fps", "60 fps" }, Size = new Size(250, 32), Font = small };
        Row(left, 36, "Window size", "Changes right away", cSize);
        Row(left, 112, "Or use your mouse", "Drag the bottom-right corner\nof VoiceMeeter in or out", new GifBox("resize.gif"));
        Row(left, 192, "Remember window size", "Opens at the size you left it", sSize);
        Label pos = Row(left, 244, "Remember window position", "Opens where you left it", sPos);
        left.Controls.Add(new Badge { Text = "Beta", Location = new Point(pos.Left + pos.PreferredWidth + 5, pos.Top + 2) });
        Row(left, 296, "Text quality", "How letters look", cText);
        Row(left, 348, "Level meters", "Lower uses less CPU", cMeter);

        wheel = new Slider { Min = 0.5m, Max = 12, Step = 0.5m, Unit = " dB", Size = new Size(250, 30), Font = small };
        wheelShift = new Slider { Min = 0.1m, Max = 3, Step = 0.1m, Unit = " dB", Size = new Size(250, 30), Font = small };
        sApp = new Switch();
        bHide = new RoundButton { Text = "Edit", Size = new Size(110, 32), Fill = UI.CardHi, Font = small, Radius = 8 };
        bNames = new RoundButton { Text = "Edit", Size = new Size(110, 32), Fill = UI.CardHi, Font = small, Radius = 8 };
        Row(right, 36, "Fader step", "Each wheel click", wheel);
        Row(right, 88, "Fine step", "Wheel with Shift held", wheelShift);
        Row(right, 140, "Show app name", "\"Spotify\" instead of the song name (Potato)", sApp);
        Row(right, 192, "Hide apps", "Keep apps off the input strips (Potato)", bHide);
        Row(right, 244, "Rename apps", "Give an app your own name (Potato)", bNames);

        cSize.Changed += () =>
        {
            int pct = Sizes[cSize.Selected]; bool live = Vm.SetSizePercent(pct);
            Say(live ? "VoiceMeeter is now " + pct + "% of its full size." : "VoiceMeeter opens at " + pct + "% the next time.", UI.Green);
        };
        sSize.Changed += () => Store(c => c.Set("misc", "restoreSize", sSize.On ? "true" : "false"));
        sPos.Changed += () => Store(c => c.Set("misc", "restorePosition", sPos.On ? "true" : "false"));
        cText.Changed += () => Store(c => c.Set("misc", "fontQuality", Quality[cText.Selected].ToString()));
        cMeter.Changed += () => Store(c => c.Set("misc", "updateIntervalUI", Meter[cMeter.Selected].ToString()));
        wheel.Changed += () => Store(c => c.Set("misc", "faderScrollStep", Num(wheel.Value)));
        wheelShift.Changed += () => Store(c => c.Set("misc", "faderShiftScrollStep", Num(wheelShift.Value)));
        sApp.Changed += () => Store(c => c.Set("potato", "alwaysUseAppName", sApp.On ? "true" : "false"));
        bHide.Click += (s, e) => EditApps(false); bNames.Click += (s, e) => EditApps(true);

        btnDefaults = new RoundButton { Text = "Default settings", Location = btnRestore.Location, Size = btnRestore.Size, Fill = UI.Bg, Border = UI.Line, Ink = Color.FromArgb(200, 200, 208), Visible = false };
        btnDefaults.Click += (s, e) => Defaults();
        btnVmRestart = new RoundButton { Text = "Restart to apply", Location = btnApply.Location, Size = btnApply.Size, Fill = UI.Red, Font = btnApply.Font, Enabled = false, Visible = false };
        btnVmRestart.Click += (s, e) => RestartVm();
        Controls.AddRange(new Control[] { page, btnDefaults, btnVmRestart });
    }
    static string Num(decimal v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
    static Label Row(Control card, int y, string title, string note, Control c)
    {
        var head = new TLabel { Text = title, Location = new Point(14, y + 8), AutoSize = true, ForeColor = UI.Text, BackColor = UI.Card, Font = new Font("Segoe UI Semibold", 10f) }; card.Controls.Add(head);
        card.Controls.Add(new TLabel { Text = note, Location = new Point(15, y + 30), AutoSize = true, ForeColor = UI.Muted, BackColor = UI.Card, Font = new Font("Segoe UI", 8.5f) });
        c.Location = new Point(card.Width - 16 - c.Width, y + 12 + (32 - c.Height) / 2); card.Controls.Add(c); c.BringToFront(); return head;
    }
    void Say(string t, Color c) { status.ForeColor = c; status.Text = t; }

    void ShowSettings()
    {
        onCommunity = false; flow.Visible = false; page.Visible = true;
        btnApply.Visible = btnRestore.Visible = btnShare.Visible = false; btnDefaults.Visible = btnVmRestart.Visible = true;
        LoadSettings();
    }
    void HideSettings()
    {
        if (page == null || btnDefaults.Parent == null || flow.Visible || !IsHandleCreated) return;
        page.Visible = false; flow.Visible = true; btnDefaults.Visible = btnVmRestart.Visible = false; btnApply.Visible = btnRestore.Visible = true;
        Say("Voicemeeter restarts for a few seconds when you apply a theme.", UI.Muted);
    }
    // an update of this app can bring a newer VoiceMeeter Chroma than the one in the Voicemeeter folder
    bool OldChroma()
    {
        try
        {
            foreach (string f in new[] { "vmchroma64.dll", "vmchroma32.dll" })
                if (!File.ReadAllBytes(Path.Combine(root, "vendor", "vmchroma", f)).SequenceEqual(File.ReadAllBytes(Path.Combine(vmDir, f)))) return true;
        }
        catch { }
        return false;
    }
    void RestartVm()
    {
        const string ok = "Done! VoiceMeeter is open with your new settings."; string theme = CurrentTheme();
        if (theme == null || !OldChroma()) { VmTask("Restarting VoiceMeeter...", () => Vm.Restart(vmDir), () => { vmChanged = false; btnVmRestart.Enabled = false; return ok; }); return; }
        page.Enabled = btnDefaults.Enabled = btnVmRestart.Enabled = false;
        try { RunEngine("-Theme \"" + theme + "\"", "Restarting VoiceMeeter..."); vmChanged = false; SetBusy(false, ""); LoadSettings(); Say(ok, UI.Green); }
        catch (OperationCanceledException) { LoadSettings(); }
        catch (Exception ex) { SetBusy(false, ""); LoadSettings(); Say(ex.Message, UI.Red); }
        page.Enabled = true;
    }
    void LoadSettings()
    {
        bool ready = HasThemedCopy() && File.Exists(CfgFile), potato = Editions(vmDir).Contains("Potato"); ChromaConfig c = null;
        if (ready) try { c = new ChromaConfig(CfgFile); } catch (Exception ex) { App.Log(ex); ready = false; }
        foreach (Control k in new Control[] { cSize, sSize, sPos, cText, cMeter, wheel, wheelShift, btnDefaults }) k.Enabled = ready;
        sApp.Enabled = bHide.Enabled = bNames.Enabled = ready && potato;
        bool old = ready && OldChroma(); btnVmRestart.Enabled = ready && (vmChanged || old);
        if (!ready) { Say("Apply any theme once to turn these settings on. The four buttons at the top work already.", UI.Gold); return; }
        int pct = Vm.SizePercent(); cSize.Selected = Array.FindIndex(Sizes, v => Math.Abs(v - pct) <= 1); cSize.Invalidate();
        sSize.Set(Yes(c.Get("misc", "restoreSize", "false"))); sPos.Set(Yes(c.Get("misc", "restorePosition", "false"))); sApp.Set(Yes(c.Get("potato", "alwaysUseAppName", "false")));
        cText.Selected = Array.IndexOf(Quality, (int)Dec(c.Get("misc", "fontQuality", "6"), 6)); cText.Invalidate();
        int ms = (int)Dec(c.Get("misc", "updateIntervalUI", "16"), 16); cMeter.Selected = Array.FindIndex(Meter, v => Math.Abs(v - ms) <= 2); cMeter.Invalidate();
        wheel.Value = Dec(c.Get("misc", "faderScrollStep", "3"), 3); wheelShift.Value = Dec(c.Get("misc", "faderShiftScrollStep", "1"), 1); wheel.Invalidate(); wheelShift.Invalidate();
        Count(bHide, c.GetItems("potato", "appBlacklist", false).Count); Count(bNames, c.GetItems("potato", "appAliasMap", true).Count);
        if (old) Say("Press Restart to apply once to turn on the new features (the sound stops for a few seconds).", UI.Gold);
        else if (vmChanged) Say("Saved. Press Restart to apply when you are ready.", UI.Gold); else Say("Every change is saved right away.", UI.Muted);
    }
    static void Count(RoundButton b, int n) { b.Text = n > 0 ? "Edit (" + n + ")" : "Edit"; }
    static bool Yes(string v) { return Regex.IsMatch(v, "^(true|yes|on|y)$", RegexOptions.IgnoreCase); }
    static decimal Dec(string v, decimal def) { decimal d; return decimal.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : def; }
    void Store(Action<ChromaConfig> change)
    {
        try
        {
            var c = new ChromaConfig(CfgFile); change(c); c.Save();
            vmChanged = Vm.Running() != null; btnVmRestart.Enabled = vmChanged || OldChroma();   // not open: it reads the new settings when it opens
            Say(vmChanged ? "Saved. Press Restart to apply when you are ready (the sound stops for a few seconds)." : "Saved. VoiceMeeter uses it the next time it opens.", vmChanged ? UI.Gold : UI.Green);
        }
        catch (Exception ex) { App.Log(ex); LoadSettings(); Say("Could not save: " + ex.Message, UI.Red); }
    }
    void EditApps(bool names)
    {
        string key = names ? "appAliasMap" : "appBlacklist";
        try
        {
            using (var d = new AppsDialog(names, new ChromaConfig(CfgFile).GetItems("potato", key, names)))
                if (d.ShowDialog(this) == DialogResult.OK) { Store(c => c.SetItems("potato", key, names, d.Items)); Count(names ? bNames : bHide, d.Items.Count); }
        }
        catch (Exception ex) { App.Log(ex); Say("Could not open the list: " + ex.Message, UI.Red); }
    }
    void Defaults()
    {
        if (Msg.Show("Put these settings back to their defaults?\n\nYour theme, hidden apps and app names are kept.", "VoiceMeeter Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Vm.SetSizePercent(100);
        Store(c =>
        {
            c.Set("misc", "faderScrollStep", "3.0"); c.Set("misc", "faderShiftScrollStep", "1.0"); c.Set("misc", "fontQuality", "6");
            c.Set("misc", "restoreSize", "true"); c.Set("misc", "restorePosition", "true"); c.Set("misc", "updateIntervalUI", "16"); c.Set("potato", "alwaysUseAppName", "true");
        });
        LoadSettings();
    }

    // ---------- quick actions ----------
    void VmTask(string doing, Action work, Func<string> done)
    {
        if (vmBusy) return; vmBusy = true; page.Enabled = btnDefaults.Enabled = btnVmRestart.Enabled = tabs.Enabled = false; Say(doing, UI.Text);
        new Thread(() =>
        {
            Exception err = null; try { work(); } catch (Exception ex) { err = ex; App.Log(ex); }
            try
            {
                BeginInvoke(new Action(() =>
                {
                    vmBusy = false; page.Enabled = tabs.Enabled = true; btnDefaults.Enabled = HasThemedCopy() && File.Exists(CfgFile); btnVmRestart.Enabled = vmChanged || OldChroma();
                    if (err != null) Say(err.Message, UI.Red); else Say(done(), UI.Green);
                }));
            }
            catch (InvalidOperationException) { }   // the window was closed
        }) { IsBackground = true }.Start();
    }
    bool NeedVm() { if (Vm.Running() != null) return true; Say("VoiceMeeter is not running. Press Open VoiceMeeter first.", UI.Gold); return false; }
    void RestartAudio() { if (NeedVm()) VmTask("Restarting the audio engine...", () => Vm.Command(vmDir, "Command.Restart", 1, null), () => "Done! The audio engine was restarted."); }
    void OpenVm()
    {
        VmTask("Opening VoiceMeeter...", () =>
        {
            if (Vm.Running() != null) { Vm.Command(vmDir, "Command.Show", 1, null); return; }
            string exe = Exes.Select(e => Path.Combine(vmDir ?? "", e[0])).FirstOrDefault(File.Exists);
            if (exe == null) throw new Exception("Voicemeeter was not found. Install it first (vb-audio.com).");
            Vm.Start(Vm.Themed(exe));
        }, () => "VoiceMeeter is open.");
    }
    void SaveVm(string file)
    {
        DateTime t = DateTime.UtcNow.AddSeconds(-2); Vm.Command(vmDir, "Command.Save", 0, file);
        for (int i = 0; i < 40; i++) { var f = new FileInfo(file); if (f.Exists && f.Length > 0 && f.LastWriteTimeUtc >= t) return; Thread.Sleep(100); }
        throw new Exception("VoiceMeeter did not save the file. Try another folder.");
    }
    void BackupVm()
    {
        if (!NeedVm()) return;
        using (var d = new SaveFileDialog { Filter = "VoiceMeeter settings (*.xml)|*.xml", Title = L.T("Back up settings"), InitialDirectory = VmDocs, FileName = "VoiceMeeter backup " + DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".xml" })
            if (d.ShowDialog(this) == DialogResult.OK) { string f = d.FileName; VmTask("Saving your settings...", () => SaveVm(f), () => "Saved: " + Path.GetFileName(f)); }
    }
    void LoadVm()
    {
        if (!NeedVm()) return;
        using (var d = new OpenFileDialog { Filter = "VoiceMeeter settings (*.xml)|*.xml", Title = L.T("Load a backup"), InitialDirectory = VmDocs })
        {
            if (d.ShowDialog(this) != DialogResult.OK) return; string f = d.FileName;
            if (Msg.Show("Load " + Path.GetFileName(f) + "?\n\nIt replaces your current VoiceMeeter settings. They are saved first as \"Before last load.xml\" in Documents\\Voicemeeter.",
                                "VoiceMeeter Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string keep = Path.Combine(VmDocs, "Before last load.xml");
            if (string.Equals(Path.GetFullPath(f), Path.GetFullPath(keep), StringComparison.OrdinalIgnoreCase)) keep = Path.Combine(VmDocs, "Before last load 2.xml");
            VmTask("Loading your settings...", () => { SaveVm(keep); Vm.Command(vmDir, "Command.Load", 0, f); }, () => "Loaded: " + Path.GetFileName(f));
        }
    }
}