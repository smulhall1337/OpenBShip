#requires -Version 7
<#
.SYNOPSIS
Launches one original executable from a scratch copy and records how it behaves.
.DESCRIPTION
Records windows, responsiveness, CPU time, graphics/input/sound modules and crash events, with
captures of the game's own window. Follows the launcher to the game it starts. At the end it asks the
window to close, and stops only processes it saw start from the test copy. Runs only from a copy under
work/compat-lab, so an original cannot be changed by the game.
#>
param(
    [Parameter(Mandatory)][string]$GameDir,
    [Parameter(Mandatory)][string]$Exe,
    [Parameter(Mandatory)][string]$OutDir,
    [string[]]$GameArgs = @(),
    [int]$Seconds = 20,
    [int]$CaptureEvery = 5,
    # Timed key presses, '<second>:<virtual key code>' separated by commas, e.g. '4:27,8:27' for Escape twice.
    # Sent only while the game is in front.
    [ValidatePattern('^(\d+:\d+(,\d+:\d+)*)?$')][string]$Keys = '',
    # Ask Windows to bring the game's window to the front during the first five seconds.
    [switch]$Activate,
    # Timed left clicks, '<second>:<x>x<y>' on the game's 640x480 picture, separated by commas. Moves the real mouse pointer.
    [ValidatePattern('^(\d+:\d+x\d+(,\d+:\d+x\d+)*)?$')][string]$Clicks = '',
    # Values to read from the running game at each second, '<name>=<hex address>:<bytes>' separated by commas.
    [ValidatePattern('^(\w+=[0-9A-Fa-f]+:[124](,\w+=[0-9A-Fa-f]+:[124])*)?$')][string]$Watch = '',
    # Windows compatibility settings for this start only, e.g. '256COLOR 640X480'. Nothing is stored in the registry.
    [ValidatePattern('^[A-Za-z0-9 ]*$')][string]$CompatLayer = '',
    # A text file read every second for more input while the game runs: 'click <x>x<y>' or 'key <virtual key code>', one per line.
    # Lines are only sent while the game is in front.
    [string]$CommandFile = '',
    # Save a full crash dump beside the results if the game crashes. Needs build/compat/crash-catcher from Build-Compat.ps1.
    [switch]$CatchCrash,
    # Do not ask the window to close; just stop the game at the end.
    [switch]$NoClose
)
$ErrorActionPreference = 'Stop'
$GameDir = (Resolve-Path $GameDir).Path
if ($GameDir -notmatch '[\\/]work[\\/]compat-lab[\\/]') { throw 'Run from a playable copy under work/compat-lab, never from an original.' }
$path = Join-Path $GameDir $Exe
if (-not (Test-Path $path)) { throw "Not found: $path" }
$OutDir = (New-Item -ItemType Directory -Force $OutDir).FullName
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Text;
public static class CompatWin {
  public delegate bool Cb(IntPtr h, IntPtr p);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L,T,R,B; }
  [DllImport("user32.dll")] static extern bool EnumWindows(Cb c, IntPtr p);
  [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h, Cb c, IntPtr p);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X,Y; }
  [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr h);
  [DllImport("user32.dll")] static extern bool AttachThreadInput(uint a, uint b, bool on);
  [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
  // Windows refuses focus changes from background processes unless they share input state with the front window.
  public static void Front(IntPtr h){uint p,me=GetCurrentThreadId(),fg=GetWindowThreadProcessId(GetForegroundWindow(),out p);AttachThreadInput(me,fg,true);try{BringWindowToTop(h);SetForegroundWindow(h);}finally{AttachThreadInput(me,fg,false);}}
  [DllImport("user32.dll")] static extern uint MapVirtualKey(uint c, uint t);
  [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint f, UIntPtr x);
  // Client area only: the frame has transparent borders where the desktop shows through.
  public static RECT Bounds(IntPtr h){RECT r;GetClientRect(h,out r);var p=new POINT();ClientToScreen(h,ref p);r.L+=p.X;r.R+=p.X;r.T+=p.Y;r.B+=p.Y;return r;}
  [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e);
  public static void Click(IntPtr h, int x, int y){var r=Bounds(h);x=x*(r.R-r.L)/640;y=y*(r.B-r.T)/480;SetCursorPos(r.L+x-3,r.T+y-3);System.Threading.Thread.Sleep(60);mouse_event(1,3,3,0,UIntPtr.Zero);System.Threading.Thread.Sleep(200);mouse_event(2,0,0,0,UIntPtr.Zero);System.Threading.Thread.Sleep(90);mouse_event(4,0,0,0,UIntPtr.Zero);}
  public static void Key(byte vk){byte s=(byte)MapVirtualKey(vk,0);keybd_event(vk,s,0,UIntPtr.Zero);System.Threading.Thread.Sleep(80);keybd_event(vk,s,2,UIntPtr.Zero);}
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr p, IntPtr a, byte[] b, IntPtr n, out IntPtr got);
  public static long Read(IntPtr p, long a, int n){var b=new byte[4];IntPtr got;if(!ReadProcessMemory(p,(IntPtr)a,b,(IntPtr)n,out got)||(int)got!=n)return -1;return BitConverter.ToUInt32(b,0);}
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  public static string Text(IntPtr h){var s=new StringBuilder(512);GetWindowText(h,s,512);return s.ToString();}
  public static string Class(IntPtr h){var s=new StringBuilder(256);GetClassName(h,s,256);return s.ToString();}
  public static uint Pid(IntPtr h){uint p;GetWindowThreadProcessId(h,out p);return p;}
  public static List<IntPtr> Top(uint pid){var l=new List<IntPtr>();EnumWindows((h,p)=>{if(Pid(h)==pid&&IsWindowVisible(h))l.Add(h);return true;},IntPtr.Zero);return l;}
  public static List<string> Children(IntPtr w){var l=new List<string>();EnumChildWindows(w,(h,p)=>{var t=Text(h);if(t.Length>0)l.Add(Class(h)+": "+t);return true;},IntPtr.Zero);return l;}
}
[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class DeviceEnumerator {}
[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IDevices { int Enum(int f, int m, out IntPtr c); [PreserveSig] int GetDefault(int flow, int role, out IDevice d); }
[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IDevice { [PreserveSig] int Activate(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
[ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISessions { int A(IntPtr g, int f, out IntPtr s); int B(IntPtr g, int f, out IntPtr v); [PreserveSig] int GetEnumerator(out ISessionEnum e); }
[ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISessionEnum { [PreserveSig] int GetCount(out int n); [PreserveSig] int GetSession(int i, out ISession s); }
[ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISession { int A(out int s); int B(out IntPtr s); int C(IntPtr s, IntPtr g); int D(out IntPtr s); int E(IntPtr s, IntPtr g); int F(out Guid g); int G(IntPtr g, IntPtr c); int H(IntPtr n); int I(IntPtr n); int J(out IntPtr s); int K(out IntPtr s); [PreserveSig] int GetProcessId(out uint p); }
[ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IMeter { [PreserveSig] int GetPeak(out float p); }
public static class CompatAudio {
  // Loudest level the process is playing now, 0 to 1. Returns -1 if it has no audio session.
  public static float Peak(uint pid){IDevice d;if(((IDevices)new DeviceEnumerator()).GetDefault(0,1,out d)!=0)return -1;var g=typeof(ISessions).GUID;object o;if(d.Activate(ref g,23,IntPtr.Zero,out o)!=0)return -1;ISessionEnum e;if(((ISessions)o).GetEnumerator(out e)!=0)return -1;int n;e.GetCount(out n);float best=-1;for(int i=0;i<n;i++){ISession s;uint p;if(e.GetSession(i,out s)!=0)continue;s.GetProcessId(out p);if(p!=pid)continue;float v;((IMeter)s).GetPeak(out v);if(v>best)best=v;}return best;}
}
'@
Add-Type @'
using System; using System.Collections.Generic; using System.Runtime.InteropServices;
// Every screen's mode, so that a game that crashes in another mode cannot leave a screen changed.
public static class CompatDisplay {
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Mode { [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string n; public short sv,dv,sz,ex; public int f,x,y,o,fo; public short c,du,yr,tt,co; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string fn; public short lp; public int bpp,w,h,fl,hz,a,b,cc,d,e,g,i,j; }
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Device { public int cb; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string text; public int flags; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string id; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string key; }
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplayDevicesW(string a,int i,ref Device d,int f);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplaySettingsW(string d,int i,ref Mode m);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int ChangeDisplaySettingsExW(string d,ref Mode m,IntPtr h,int f,IntPtr l);
  static readonly Dictionary<string,Mode> before = new Dictionary<string,Mode>();
  static string Text(Mode m) { return m.w + "x" + m.h + "x" + m.bpp + "@" + m.hz; }
  static Mode Now(string d) { var m = new Mode(); m.sz = (short)Marshal.SizeOf(typeof(Mode)); EnumDisplaySettingsW(d, -1, ref m); return m; }
  public static void Save() { before.Clear(); for (int i = 0; ; i++) { var d = new Device(); d.cb = Marshal.SizeOf(typeof(Device)); if (!EnumDisplayDevicesW(null, i, ref d, 0)) break; if ((d.flags & 1) != 0) before[d.name] = Now(d.name); } }
  // Returns one line for each screen: its mode before, the mode the game left, and the mode after putting it back.
  public static string[] Restore() {
    var r = new List<string>();
    foreach (var k in before) { var left = Now(k.Key); var line = k.Key + " " + Text(k.Value); if (Text(left) != Text(k.Value)) { var m = k.Value; int e = ChangeDisplaySettingsExW(k.Key, ref m, IntPtr.Zero, 0, IntPtr.Zero); line += ", left at " + Text(left) + ", put back to " + Text(Now(k.Key)) + (e == 0 ? "" : " (error " + e + ")"); } r.Add(line); }
    return r.ToArray();
  }
}
'@
[void][CompatWin]::SetProcessDPIAware()
[CompatDisplay]::Save()
$start = Get-Date
$info = @{ FilePath = $path; WorkingDirectory = $GameDir; PassThru = $true }
if ($GameArgs.Count) { $info.ArgumentList = $GameArgs }
$watches = @($Watch -split ',' -ne '' | ForEach-Object { $n, $a, $b = $_ -split '[=:]'; @{ name = $n; at = [Convert]::ToInt64($a, 16); bytes = [int]$b } })
$values = @(); $chain = @($Exe); $all = @()
# The launcher starts a game and ends, and a game starts the launcher again: follow whichever is running now.
function Find-Next { Get-Process -Name Bs, BShip, BShipL -ErrorAction SilentlyContinue | Where-Object { $_.Path -and $_.Path.StartsWith($GameDir + '\', 'OrdinalIgnoreCase') -and $_.StartTime -ge $start.AddSeconds(-1) -and $_.Id -notin $all.Id } | Sort-Object StartTime | Select-Object -Last 1 }
$samples = @(); $sent = @(); $modules = @(); $launchError = $null; $p = $null
$oldLayer = $env:__COMPAT_LAYER; if ($CompatLayer) { $env:__COMPAT_LAYER = $CompatLayer }
try { $p = Start-Process @info; $null = $p.Handle; $all += $p } catch { $launchError = $_.Exception.Message } finally { $env:__COMPAT_LAYER = $oldLayer }
$done = 0
if ($p -and $CatchCrash) {
    $catcher = Join-Path $PSScriptRoot '../build/compat/crash-catcher/crash_catcher.exe'
    $dump = Join-Path $OutDir ([IO.Path]::GetFileNameWithoutExtension($Exe) + '.dmp')
    $null = Start-Process $catcher -ArgumentList $p.Id, ('"{0}"' -f $dump) -WindowStyle Hidden -PassThru
}
try { if ($p) { try {
    for ($s = 1; $s -le $Seconds; $s++) {
        # Keep to the wall clock: captures take time, and scripted controller input runs on real seconds.
        $wait = $s * 1000 - ((Get-Date) - $start).TotalMilliseconds
        if ($wait -gt 0) { Start-Sleep -Milliseconds $wait }
        $next = Find-Next
        if ($next) { $null = $next.Handle; $p = $next; $all += $p; $chain += "$($p.ProcessName) at ${s}s" }
        $p.Refresh(); if ($p.HasExited) { break }
        if ($watches) { $row = [ordered]@{ second = $s }; foreach ($w in $watches) { $row[$w.name] = [CompatWin]::Read($p.Handle, $w.at, $w.bytes) }; $values += $row }
        $front = [CompatWin]::GetForegroundWindow()
        if ($Activate -and $s -le 5 -and [CompatWin]::Pid($front) -ne $p.Id) { foreach ($h in [CompatWin]::Top([uint32]$p.Id)) { [CompatWin]::Front($h) } }
        foreach ($k in ($Keys -split ',' -ne '')) {
            $at, $vk = $k -split ':'
            if ([int]$at -ne $s) { continue }
            $ok = [CompatWin]::Pid([CompatWin]::GetForegroundWindow()) -eq $p.Id
            if ($ok) { [CompatWin]::Key([byte]$vk) }
            $sent += [ordered]@{ second = $s; key = [int]$vk; sent = $ok }
        }
        foreach ($c in ($Clicks -split ',' -ne '')) {
            $at, $x, $y = $c -split '[:x]'
            if ([int]$at -ne $s) { continue }
            $h = [CompatWin]::GetForegroundWindow(); $ok = [CompatWin]::Pid($h) -eq $p.Id
            if ($ok) { [CompatWin]::Click($h, [int]$x, [int]$y) }
            $sent += [ordered]@{ second = $s; key = "${x}x$y"; sent = $ok }
        }
        if ($CommandFile -and (Test-Path $CommandFile)) {
            $lines = @(Get-Content $CommandFile | Where-Object { $_ -match '^(click \d+x\d+|key \d+)$' })
            foreach ($line in @($lines | Select-Object -Skip $done)) {
                $what, $arg = $line -split ' '; $h = [CompatWin]::GetForegroundWindow(); $ok = [CompatWin]::Pid($h) -eq $p.Id
                if ($ok) { if ($what -eq 'key') { [CompatWin]::Key([byte]$arg) } else { $x, $y = $arg -split 'x'; [CompatWin]::Click($h, [int]$x, [int]$y) } }
                $sent += [ordered]@{ second = $s; key = $arg; sent = $ok }; $done++
            }
        }
        if ($s % $CaptureEvery -and $s -ne 2) { continue }
        try { $modules = @($p.Modules | Where-Object ModuleName -match '^(ddraw|d3d|dgvoodoo|glide|dinput|dsound|dplay|qmixer|smack|xinput|apphelp|aclayers|acgenral|opengl|vulkan)' | ForEach-Object { $_.FileName } | Sort-Object -Unique) } catch {}
        $windows = @(foreach ($h in [CompatWin]::Top([uint32]$p.Id)) {
            $r = [CompatWin]::Bounds($h)
            $w = $r.R - $r.L; $ht = $r.B - $r.T; $fg = [CompatWin]::GetForegroundWindow() -eq $h; $file = $null; $hash = $null
            # Capture only while the game's window is in front, so nothing else on the desktop is recorded.
            if ($fg -and $w -gt 0 -and $ht -gt 0) {
                $file = '{0}-{1:d3}s.png' -f [IO.Path]::GetFileNameWithoutExtension($Exe), $s
                $b = [Drawing.Bitmap]::new($w, $ht); $g = [Drawing.Graphics]::FromImage($b)
                try { $g.CopyFromScreen($r.L, $r.T, 0, 0, $b.Size); $b.Save((Join-Path $OutDir $file)); $hash = (Get-FileHash (Join-Path $OutDir $file)).Hash.Substring(0, 8) } catch { $file = "capture failed: $($_.Exception.Message)" } finally { $g.Dispose(); $b.Dispose() }
            }
            [ordered]@{ title = [CompatWin]::Text($h); class = [CompatWin]::Class($h); width = $w; height = $ht; foreground = $fg; text = [CompatWin]::Children($h); capture = $file; picture = $hash }
        })
        $owner = Get-Process -Id ([CompatWin]::Pid([CompatWin]::GetForegroundWindow())) -ErrorAction SilentlyContinue
        $samples += [ordered]@{ second = $s; actual = [math]::Round(((Get-Date) - $start).TotalSeconds, 1); frontProcess = $owner.ProcessName; audioPeak = [math]::Round([CompatAudio]::Peak([uint32]$p.Id), 3); responding = $p.Responding; cpuSeconds = [math]::Round($p.TotalProcessorTime.TotalSeconds, 2); memoryMB = [math]::Round($p.WorkingSet64 / 1MB); windows = $windows }
    }
    $p.Refresh(); $survived = -not $p.HasExited; $closed = $null
    if ($survived -and !$NoClose) { foreach ($h in [CompatWin]::Top([uint32]$p.Id)) { [void][CompatWin]::PostMessage($h, 0x10, [IntPtr]::Zero, [IntPtr]::Zero) }; $closed = if ($p.WaitForExit(5000)) { '0x{0:X8}' -f $p.ExitCode } else { 'did not close within 5 seconds' } }
    $exit = if ($survived) { $null } else { '0x{0:X8}' -f $p.ExitCode }
    $lived = if ($survived) { $Seconds } else { [math]::Round(($p.ExitTime - $start).TotalSeconds, 1) }
} finally { foreach ($q in $all) { if (-not $q.HasExited) { Stop-Process -Id $q.Id -Force; [void]$q.WaitForExit(5000) } } } }
} finally { Start-Sleep -Milliseconds 500; $displays = [CompatDisplay]::Restore() }
Start-Sleep -Seconds 2
$events = @(Get-WinEvent -FilterHashtable @{ LogName = 'Application'; ProviderName = 'Application Error'; StartTime = $start } -ErrorAction SilentlyContinue |
    Where-Object { $_.Properties[0].Value -in 'Bs.exe', 'BShip.exe', 'BShipL.exe' } | ForEach-Object { [ordered]@{ program = $_.Properties[0].Value; module = $_.Properties[3].Value; code = $_.Properties[6].Value; offset = $_.Properties[7].Value } })
$result = [ordered]@{ exe = $Exe; sha256 = (Get-FileHash $path).Hash; args = $GameArgs; compatLayer = $CompatLayer; launchError = $launchError; aliveAtEnd = $survived; secondsAlive = $lived; exitCode = $exit; closeResult = $closed; programs = $chain; displays = $displays; crashEvents = $events; modules = $modules; keys = $sent; values = $values; samples = $samples }
$json = Join-Path $OutDir ([IO.Path]::GetFileNameWithoutExtension($Exe) + '.json')
$result | ConvertTo-Json -Depth 8 | Set-Content $json
Get-Content $json -Raw
