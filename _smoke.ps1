$cs = @"
using System; using System.Text; using System.Collections.Generic; using System.Runtime.InteropServices;
public class WT {
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    public static string Txt(IntPtr h){ var s=new StringBuilder(512); GetWindowText(h,s,512); return s.ToString(); }
    public static List<string> Titles(uint pid){ var l=new List<string>(); EnumWindows((h,x)=>{ uint p; GetWindowThreadProcessId(h,out p); if(p==pid && IsWindowVisible(h)) l.Add(Txt(h)); return true; }, IntPtr.Zero); return l; }
}
"@
if (-not ("WT" -as [type])) { Add-Type -TypeDefinition $cs }
$exe = "D:\PirateParrotDownloader_git\src\PirateParrot.App\bin\Debug\net8.0-windows\PirateParrotDownloader.exe"
$p = Start-Process -FilePath $exe -PassThru
$title = ""
for ($i = 0; $i -lt 20; $i++) {
    Start-Sleep -Seconds 1
    if ($p.HasExited) { break }
    foreach ($t in [WT]::Titles([uint32]$p.Id)) { if ($t -like "PirateParrotDownloader*") { $title = $t; break } }
    if ($title -ne "") { break }
}
if ($p.HasExited) { "RESULT=CRASH exit=$($p.ExitCode)" }
else { "TITLE=[" + $title + "]"; if ($title -ne "") { "RESULT=OK" } else { "RESULT=NO_WINDOW" } }
try { $p.Kill() } catch {}
