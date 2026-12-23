#requires -Version 7
<#
.SYNOPSIS
Shrink the finished research archive without losing or moving any file.
.DESCRIPTION
Run the steps in order. Each can be repeated safely.
  Record    Hash every file and save path, size, time and SHA-256 in manifest.tsv.gz.
  Measure   Say how much room the archive takes and what merging would save. Changes nothing.
  Merge     Store identical files once; every path stays, as a hard link to the single copy.
  Compress  Apply Windows' transparent LZX compression. Files still open normally.
  Protect   Mark the files read-only, because a change to one merged file changes all its copies.
  Verify    Read every file back and compare it with the manifest.
Ask the user before Merge, Compress or Protect: they replace files with links or change how files are stored.
Merged files share one modified time; the manifest keeps each original time.
.EXAMPLE
pwsh -File scripts/Compact-Archive.ps1 -Step Verify
#>
param(
    [Parameter(Mandatory)][ValidateSet('Record', 'Measure', 'Merge', 'Compress', 'Protect', 'Verify')][string]$Step,
    [string]$Folder = (Join-Path $PSScriptRoot '../work/reverse-engineering'),
    [string[]]$Groups = @('root', 'work', 'build', 'outputs'),
    [ValidateRange(1, 32)][int]$Threads = 4
)
$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System; using System.Collections.Concurrent; using System.Collections.Generic; using System.ComponentModel;
using System.IO; using System.IO.Compression; using System.Linq; using System.Runtime.InteropServices;
using System.Security.Cryptography; using System.Threading; using System.Threading.Tasks; using Microsoft.Win32.SafeHandles;

public static class ArchiveTool {
    public sealed record Entry(string Path, long Size, long Time, string Hash);
    const long Smallest = 1024;         // Smaller files take almost no room of their own.
    const int LinksPerCopy = 1000;      // NTFS allows 1,024 names for one file.
    static readonly HashSet<string> Packed = new(StringComparer.OrdinalIgnoreCase) { ".gz", ".zip", ".png", ".cab", ".docx", ".zst" };

    [StructLayout(LayoutKind.Sequential, Pack = 4)] struct Info { public uint Attributes; public long Created, Read, Written; public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow; }
    [DllImport("kernel32", SetLastError = true)] static extern bool GetFileInformationByHandle(SafeFileHandle file, out Info info);
    [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool CreateHardLinkW(string link, string target, IntPtr security);
    [DllImport("kernel32", SetLastError = true)] static extern bool DeviceIoControl(SafeFileHandle file, uint code, int[] input, int inputSize, IntPtr output, int outputSize, out int returned, IntPtr overlapped);
    [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)] static extern uint GetCompressedFileSizeW(string file, out uint high);

    static string Raw(string path) => @"\\?\" + path;
    static ulong Id(SafeFileHandle file) { if (!GetFileInformationByHandle(file, out var i)) throw new Win32Exception(); return (ulong)i.IndexHigh << 32 | i.IndexLow; }
    static ulong Id(string path) { using var h = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read); return Id(h); }
    static string Hash(SafeFileHandle file) { using var s = new FileStream(file, FileAccess.Read, 1 << 20); return Convert.ToHexString(SHA256.HashData(s)); }
    static string Hash(string path) { using var h = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.SequentialScan); return Hash(h); }
    static string Gb(long bytes) => (bytes / 1073741824.0).ToString("N2") + " GB";

    static List<string> Files(string root, string[] groups) {
        var options = new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = false };
        var found = new List<string>();
        // A few old folders link to build/current, which is not part of the archive. Do not follow those links.
        void Walk(DirectoryInfo d) { foreach (var e in d.EnumerateFileSystemInfos("*", options)) {
            if (e.LinkTarget != null) continue;
            if (e is FileInfo) found.Add(e.FullName); else Walk((DirectoryInfo)e); } }
        foreach (var g in groups) { var d = Path.Combine(root, g); if (Directory.Exists(d)) Walk(new DirectoryInfo(d)); }
        return found;
    }
    static string Manifest(string root) => Path.Combine(root, "manifest.tsv.gz");
    static List<Entry> Load(string root) {
        using var r = new StreamReader(new GZipStream(File.OpenRead(Manifest(root)), CompressionMode.Decompress));
        var list = new List<Entry>(); string line;
        while ((line = r.ReadLine()) != null) { var p = line.Split('\t'); list.Add(new Entry(Path.Combine(root, p[3]), long.Parse(p[1]), DateTime.Parse(p[2], null, System.Globalization.DateTimeStyles.RoundtripKind).Ticks, p[0])); }
        return list;
    }
    static void Each<T>(IEnumerable<T> items, int threads, string what, long total, Func<T, long> work) {
        long done = 0; int last = -1;
        Parallel.ForEach(Partitioner.Create(items, EnumerablePartitionerOptions.NoBuffering), new ParallelOptions { MaxDegreeOfParallelism = threads }, x => {
            var now = Interlocked.Add(ref done, work(x)); int tenth = total == 0 ? 10 : (int)(now * 20 / total);
            if (tenth > Volatile.Read(ref last) && Interlocked.Exchange(ref last, tenth) < tenth) Console.WriteLine($"{DateTime.Now:HH:mm:ss} {what} {tenth * 5}%"); });
    }

    public static string Record(string root, string[] groups, int threads) {
        if (File.Exists(Manifest(root))) throw new IOException("manifest.tsv.gz already exists. It describes the original files; keep it.");
        var files = Files(root, groups).Select(p => new FileInfo(p)).ToList(); var all = new ConcurrentBag<Entry>();
        Each(files, threads, "recorded", files.Sum(f => f.Length + 1), f => { all.Add(new Entry(f.FullName, f.Length, f.LastWriteTimeUtc.Ticks, Hash(f.FullName))); return f.Length + 1; });
        var temp = Manifest(root) + ".new";
        using (var w = new StreamWriter(new GZipStream(File.Create(temp), CompressionLevel.Optimal)))
            foreach (var e in all.OrderBy(e => e.Path, StringComparer.Ordinal)) w.Write($"{e.Hash}\t{e.Size}\t{new DateTime(e.Time, DateTimeKind.Utc):O}\t{Path.GetRelativePath(root, e.Path)}\n");
        File.Move(temp, Manifest(root));
        return $"recorded {all.Count} files, {Gb(all.Sum(e => e.Size))}";
    }

    // Record compared full contents. This makes sure the file has not been written since.
    static void Unchanged(Entry e) { var f = new FileInfo(e.Path); if (f.Length != e.Size || f.LastWriteTimeUtc.Ticks != e.Time) throw new IOException("Changed since it was recorded: " + e.Path); }

    public static string Merge(string root, int threads) {
        var groups = Load(root).Where(e => e.Size >= Smallest).GroupBy(e => (e.Hash, e.Size)).Where(g => g.Count() > 1)
            .SelectMany(g => g.OrderBy(e => e.Path, StringComparer.Ordinal).Chunk(LinksPerCopy)).Where(c => c.Length > 1).ToList();
        long merged = 0, saved = 0, already = 0;
        Each(groups, threads, "merged", groups.Sum(g => (long)g.Length), g => {
            var keep = g[0]; ulong id = Id(keep.Path); Unchanged(keep);
            foreach (var e in g.Skip(1)) {
                if (Id(e.Path) == id) { Interlocked.Increment(ref already); continue; }
                Unchanged(e);
                var temp = e.Path + ".merge";
                if (File.Exists(temp)) { if (Id(temp) != id) throw new IOException("In the way: " + temp); File.SetAttributes(temp, FileAttributes.Normal); File.Delete(temp); }
                if (!CreateHardLinkW(Raw(temp), Raw(keep.Path), IntPtr.Zero)) throw new Win32Exception(Marshal.GetLastWin32Error(), temp);
                File.SetAttributes(e.Path, FileAttributes.Normal);
                File.Move(temp, e.Path, true);          // Replaces the repeat in one step.
                Interlocked.Increment(ref merged); Interlocked.Add(ref saved, e.Size);
            }
            return g.Length; });
        return $"merged {merged} repeats, {Gb(saved)}; {already} were already merged";
    }

    // One path for each stored file.
    static List<Entry> Stored(IEnumerable<Entry> entries, int threads) {
        var seen = new ConcurrentDictionary<ulong, Entry>();
        Parallel.ForEach(entries, new ParallelOptions { MaxDegreeOfParallelism = threads }, e => seen.TryAdd(Id(e.Path), e));
        return seen.Values.ToList();
    }

    static long Disk(string path) { uint low = GetCompressedFileSizeW(Raw(path), out uint high); return ((long)high << 32) + low; }
    public static string Measure(string root, int threads) {
        var entries = Load(root); var stored = Stored(entries, threads); long now = 0, after = 0, repeats = 0;
        var size = new ConcurrentDictionary<string, long>();
        Parallel.ForEach(stored, new ParallelOptions { MaxDegreeOfParallelism = threads }, e => { long d = (Disk(e.Path) + 4095) / 4096 * 4096; Interlocked.Add(ref now, d); size.TryAdd(e.Path, d); });
        foreach (var g in stored.GroupBy(e => (e.Hash, e.Size))) { int copies = g.Key.Size < Smallest ? g.Count() : 1; after += g.Take(copies).Sum(e => size[e.Path]); repeats += g.Count() - copies; }
        return $"{entries.Count} files list as {Gb(entries.Sum(e => e.Size))}; held in {stored.Count} stored files taking {Gb(now)}; merging {repeats} repeats would leave {Gb(after)}";
    }

    public static string Compress(string root, int threads) {
        var files = Stored(Load(root), threads); long tried = 0, useful = 0;
        // Provider 2 is per-file compression, algorithm 1 is LZX.
        int[] request = { 1, 2, 1, 1, 0 };
        Each(files.Where(e => e.Size > 4096 && !Packed.Contains(Path.GetExtension(e.Path))).ToList(), threads, "compressed", files.Where(e => e.Size > 4096 && !Packed.Contains(Path.GetExtension(e.Path))).Sum(e => e.Size), e => {
            using var h = File.OpenHandle(e.Path, FileMode.Open, FileAccess.Read, FileShare.Read);
            Interlocked.Increment(ref tried);
            if (DeviceIoControl(h, 0x9030C, request, 20, IntPtr.Zero, 0, out _, IntPtr.Zero)) Interlocked.Increment(ref useful);
            else { int error = Marshal.GetLastWin32Error(); if (error != 344) throw new Win32Exception(error, e.Path); }   // 344: would not get smaller.
            return e.Size; });
        long disk = 0; Parallel.ForEach(files, e => { uint low = GetCompressedFileSizeW(Raw(e.Path), out uint high); Interlocked.Add(ref disk, (long)high << 32 | low); });
        return $"compressed {useful} of {tried} stored files; {files.Count} files now hold {Gb(disk)}";
    }

    public static string Protect(string root, int threads) {
        var files = Stored(Load(root), threads);
        Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = threads }, e => File.SetAttributes(e.Path, File.GetAttributes(e.Path) | FileAttributes.ReadOnly));
        return $"marked {files.Count} stored files read-only";
    }

    public static string Verify(string root, string[] groups, int threads) {
        var entries = Load(root); var bad = new ConcurrentQueue<string>(); var hashes = new ConcurrentDictionary<ulong, Lazy<string>>(); long bytes = 0;
        Each(entries, threads, "verified", entries.Count, e => {
            try {
                using var h = File.OpenHandle(e.Path, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.SequentialScan);
                var hash = hashes.GetOrAdd(Id(h), _ => new Lazy<string>(() => { Interlocked.Add(ref bytes, e.Size); return Hash(e.Path); }));
                if (hash.Value != e.Hash) bad.Enqueue("differs: " + e.Path);
            } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { bad.Enqueue(x.Message); }
            return 1; });
        var known = entries.Select(e => e.Path).ToHashSet(StringComparer.OrdinalIgnoreCase); int extra = Files(root, groups).Count(p => !known.Contains(p));
        if (!bad.IsEmpty) throw new IOException($"{bad.Count} files do not match the manifest:\n" + string.Join("\n", bad.Take(20)));
        return $"verified {entries.Count} files, {Gb(entries.Sum(e => e.Size))} as recorded, held in {hashes.Count} stored files of {Gb(bytes)}; {extra} files are newer than the manifest";
    }
}
'@
$root = (Resolve-Path -LiteralPath $Folder).Path
switch ($Step) {
    'Record' { [ArchiveTool]::Record($root, $Groups, $Threads) }
    'Measure' { [ArchiveTool]::Measure($root, $Threads) }
    'Merge' { [ArchiveTool]::Merge($root, $Threads) }
    'Compress' { [ArchiveTool]::Compress($root, $Threads) }
    'Protect' { [ArchiveTool]::Protect($root, $Threads) }
    'Verify' { [ArchiveTool]::Verify($root, $Groups, $Threads) }
}
