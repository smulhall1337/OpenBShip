#requires -Version 7
<#
.SYNOPSIS
Keeps the finished research as one compressed file, and takes items back out of it.
.DESCRIPTION
The archive is work/reverse-engineering/research.tar.zst. Identical files are stored once; the others are
links to them. Windows' own tar.exe and Explorer can open it. manifest.tsv.gz beside it lists every file's
SHA-256, size, time and path. Run the first four steps in order:
  Record       Hash every loose file and write the manifest.
  Pack         Write the archive, checking each file against the manifest on the way in.
  Verify       Read the whole archive back and compare every file with the manifest.
  RemoveLoose  Delete the loose files the verified archive holds. Anything new or changed is kept. Ask the user first.
  Restore      Put items back as loose files: -Item work/analysis-tools. Reads the whole archive, whatever the item's size.
.EXAMPLE
pwsh -File scripts/Pack-Archive.ps1 -Step Restore -Item 'work/analysis-tools,outputs/IdSend4643-Recovery.zip'
#>
param(
    [Parameter(Mandatory)][ValidateSet('Record', 'Pack', 'Verify', 'RemoveLoose', 'Restore')][string]$Step,
    [string[]]$Item = @(),
    [string]$Folder = (Join-Path $PSScriptRoot '../work/reverse-engineering'),
    [string[]]$Groups = @('root', 'work', 'build', 'outputs'),
    [ValidateRange(1, 16)][int]$Threads = 4
)
$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System; using System.Collections.Concurrent; using System.Collections.Generic; using System.Diagnostics; using System.Formats.Tar;
using System.Globalization; using System.IO; using System.IO.Compression; using System.Linq; using System.Security.Cryptography; using System.Text; using System.Threading; using System.Threading.Tasks;

public static class PackTool {
    public sealed record Entry(string Name, long Size, DateTime Time, string Hash);   // Name is relative, with forward slashes.
    const int LinksPerCopy = 1000;      // NTFS allows 1,024 names for one file, and tar.exe extracts links as links.
    const int Small = 4 << 20;
    static string Raw(string root, string name) => @"\\?\" + Path.GetFullPath(root) + @"\" + name.Replace('/', '\\');
    static string Gb(long bytes) => (bytes / 1073741824.0).ToString("N2") + " GB";
    static string Manifest(string root) => Path.Combine(root, "manifest.tsv.gz");
    static string Archive(string root) => Path.Combine(root, "research.tar.zst");
    static string Seal(string root) => Path.Combine(root, "verified.txt");
    static readonly string TarExe = Path.Combine(Environment.SystemDirectory, "tar.exe");

    sealed class Tree { public List<string> Files = new(), Empty = new(), Links = new(), Folders = new(); }
    static Tree Walk(string root, string[] groups) {
        var t = new Tree(); var options = new EnumerationOptions { AttributesToSkip = 0, IgnoreInaccessible = false }; int cut = Raw(root, "").Length;
        string Name(string full) => full.Substring(cut).Replace('\\', '/');
        void Go(DirectoryInfo d) { bool any = false;
            foreach (var e in d.EnumerateFileSystemInfos("*", options)) { any = true;
                if (e.Attributes.HasFlag(FileAttributes.ReparsePoint) && e.LinkTarget != null) t.Links.Add(Name(e.FullName) + "\t" + e.LinkTarget);       // A few old folders link to build/current. Never followed.
                else if (e is FileInfo) t.Files.Add(Name(e.FullName)); else { t.Folders.Add(Name(e.FullName)); Go((DirectoryInfo)e); } }
            if (!any) t.Empty.Add(Name(d.FullName)); }
        foreach (var g in groups) { var d = new DirectoryInfo(Raw(root, g)); if (d.Exists) { t.Folders.Add(g); Go(d); } }
        return t;
    }
    static List<Entry> Load(string root) {
        using var r = new StreamReader(new GZipStream(File.OpenRead(Manifest(root)), CompressionMode.Decompress)); var list = new List<Entry>(); string line;
        while ((line = r.ReadLine()) != null) { var p = line.Split('\t'); list.Add(new Entry(p[3].Replace('\\', '/'), long.Parse(p[1]), DateTime.Parse(p[2], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind), p[0])); }
        return list;
    }
    static Action<long> Progress(string what, long total) { long done = 0; int last = 0; return n => { int part = (int)(Interlocked.Add(ref done, n) * 10 / Math.Max(1, total)); if (part > Volatile.Read(ref last)) { Volatile.Write(ref last, part); Console.WriteLine($"{DateTime.Now:HH:mm:ss} {what} {part * 10}%"); } }; }

    public static string Record(string root, string[] groups, int threads) {
        if (File.Exists(Manifest(root))) throw new IOException("manifest.tsv.gz already exists. It describes the original files; keep it.");
        var files = Walk(root, groups).Files; var all = new ConcurrentBag<Entry>(); var tell = Progress("recorded", files.Count);
        Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = threads }, n => { var f = new FileInfo(Raw(root, n)); using var s = f.OpenRead(); all.Add(new Entry(n, f.Length, f.LastWriteTimeUtc, Convert.ToHexString(SHA256.HashData(s)))); tell(1); });
        var temp = Manifest(root) + ".new";
        using (var w = new StreamWriter(new GZipStream(File.Create(temp), CompressionLevel.Optimal))) foreach (var e in all.OrderBy(e => e.Name, StringComparer.Ordinal)) w.Write($"{e.Hash}\t{e.Size}\t{e.Time:O}\t{e.Name}\n");
        File.Move(temp, Manifest(root)); return $"recorded {all.Count} files, {Gb(all.Sum(e => e.Size))}";
    }

    // Which path carries each content, and which paths are links to it. Similar names sit together because they compress better.
    static (List<Entry> stored, List<(Entry link, Entry to)> links) Plan(List<Entry> all) {
        var stored = new List<Entry>(); var links = new List<(Entry, Entry)>();
        foreach (var g in all.GroupBy(e => (e.Hash, e.Size))) foreach (var c in g.OrderBy(e => e.Name, StringComparer.Ordinal).Chunk(LinksPerCopy)) { stored.Add(c[0]); foreach (var e in c.Skip(1)) links.Add((e, c[0])); }
        string Kind(Entry e) => Path.GetExtension(e.Name).ToLowerInvariant() + "/" + new string(Path.GetFileName(e.Name).Where(ch => !char.IsDigit(ch)).ToArray()).ToLowerInvariant();
        return (stored.Select(e => (Kind(e), e)).OrderBy(x => x.Item1, StringComparer.Ordinal).ThenBy(x => x.e.Name, StringComparer.Ordinal).Select(x => x.e).ToList(), links.OrderBy(x => x.Item1.Name, StringComparer.Ordinal).ToList());
    }
    static Process Tar(params string[] arguments) { var i = new ProcessStartInfo(TarExe) { RedirectStandardInput = true, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true }; foreach (var a in arguments) i.ArgumentList.Add(a); var p = Process.Start(i); try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (InvalidOperationException) { } return p; }
    static PaxTarEntry Make(TarEntryType type, string name, DateTime time) => new(type, name) { UserName = "user", GroupName = "user", ModificationTime = new DateTimeOffset(DateTime.SpecifyKind(time, DateTimeKind.Utc)) };

    public static string Pack(string root, string[] groups, int threads) {
        if (File.Exists(Archive(root))) throw new IOException("research.tar.zst already exists.");
        var all = Load(root); var tree = Walk(root, groups); var known = all.Select(e => e.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var extra = tree.Files.Where(n => !known.Contains(n)).ToList(); if (extra.Count > 0) throw new IOException($"{extra.Count} files are not in the manifest, such as {extra[0]}");
        var (stored, links) = Plan(all); var temp = Archive(root) + ".new"; File.Delete(temp);
        using var p = Tar("--zstd", "--options", "zstd:compression-level=9,zstd:threads=" + threads, "-cf", temp, "@-"); var errors = new ConcurrentQueue<string>();
        var tell = Progress("packed", stored.Sum(e => e.Size + 4096));
        try {
            using (var tar = new TarWriter(p.StandardInput.BaseStream, TarEntryFormat.Pax, true)) {
                void Text(string name, string text) { var e = Make(TarEntryType.RegularFile, name, DateTime.UtcNow); e.DataStream = new MemoryStream(Encoding.UTF8.GetBytes(text)); tar.WriteEntry(e); }
                Text("links.tsv", string.Concat(tree.Links.Order(StringComparer.Ordinal).Select(l => l + "\n")));
                { var e = Make(TarEntryType.RegularFile, "manifest.tsv.gz", DateTime.UtcNow); using var s = File.OpenRead(Manifest(root)); e.DataStream = s; tar.WriteEntry(e); }
                foreach (var d in tree.Empty.Order(StringComparer.Ordinal)) tar.WriteEntry(Make(TarEntryType.Directory, d + "/", DateTime.UtcNow));
                byte[] Read(Entry e) { var b = File.ReadAllBytes(Raw(root, e.Name)); if (b.LongLength != e.Size || Convert.ToHexString(SHA256.HashData(b)) != e.Hash) throw new IOException("Changed since it was recorded: " + e.Name); return b; }
                // Read ahead a little, but write in order.
                var ahead = new Queue<(Entry e, Task<byte[]> data)>(); int next = 0; long held = 0;
                while (next < stored.Count || ahead.Count > 0) {
                    while (next < stored.Count && ahead.Count < 256 && held < 128L << 20) { var e = stored[next++]; bool small = e.Size <= Small; if (small) held += e.Size; ahead.Enqueue((e, small ? Task.Run(() => Read(e)) : null)); }
                    var (now, data) = ahead.Dequeue(); var entry = Make(TarEntryType.RegularFile, now.Name, now.Time);
                    if (data != null) { entry.DataStream = new MemoryStream(data.GetAwaiter().GetResult()); tar.WriteEntry(entry); held -= now.Size; }
                    else { using var f = File.OpenRead(Raw(root, now.Name)); if (f.Length != now.Size) throw new IOException("Changed since it was recorded: " + now.Name); if (Convert.ToHexString(SHA256.HashData(f)) != now.Hash) throw new IOException("Changed since it was recorded: " + now.Name); f.Position = 0; entry.DataStream = f; tar.WriteEntry(entry); }
                    tell(now.Size + 4096);
                }
                foreach (var (link, to) in links) { var e = Make(TarEntryType.HardLink, link.Name, link.Time); e.LinkName = to.Name; tar.WriteEntry(e); }
            }
            p.StandardInput.Close(); p.WaitForExit(); if (p.ExitCode != 0) throw new IOException("tar.exe failed: " + p.ExitCode);
        } catch { try { p.Kill(); p.WaitForExit(); } catch (InvalidOperationException) { } File.Delete(temp); throw; }
        File.Move(temp, Archive(root)); return $"packed {all.Count} files, {Gb(all.Sum(e => e.Size))}, as {stored.Count} stored files and {links.Count} links; the archive takes {Gb(new FileInfo(Archive(root)).Length)}";
    }

    // Windows' tar.exe undoes the compression; each entry then passes through here.
    // It passes them on in GNU form, because .NET loses the start of 100 to 255 character paths in tar.exe's pax form.
    static void Read(string root, Action<TarEntry> each) {
        using var p = Tar("-cf", "-", "--format", "gnutar", "--options", "gnutar:hdrcharset=UTF-8", "@" + Archive(root)); p.StandardInput.Close();
        try { using (var tar = new TarReader(new BufferedStream(p.StandardOutput.BaseStream, 1 << 20), false)) { TarEntry e; while ((e = tar.GetNextEntry(false)) != null) each(e); }
            p.WaitForExit(); if (p.ExitCode != 0) throw new IOException("tar.exe failed to read the archive: " + p.ExitCode);
        } catch { try { p.Kill(); } catch (InvalidOperationException) { } throw; }
    }
    static string Digest(string path) { using var s = File.OpenRead(path); return Convert.ToHexString(SHA256.HashData(s)); }

    public static string Verify(string root) {
        File.Delete(Seal(root)); var all = Load(root).ToDictionary(e => e.Name, StringComparer.Ordinal); var good = new HashSet<string>(StringComparer.Ordinal); var bad = new List<string>(); int stored = 0, links = 0;
        var tell = Progress("verified", Plan(all.Values.ToList()).stored.Sum(e => e.Size + 4096));
        Read(root, t => {
            if (t.EntryType == TarEntryType.Directory || t.Name is "links.tsv" or "manifest.tsv.gz") return;
            if (!all.TryGetValue(t.Name, out var e)) { bad.Add("not in the manifest: " + t.Name); return; }
            if (t.EntryType == TarEntryType.HardLink) { if (good.Contains(t.LinkName) && all[t.LinkName].Hash == e.Hash && good.Add(t.Name)) links++; else bad.Add("wrong link: " + t.Name); return; }
            var hash = Convert.ToHexString(t.DataStream == null ? SHA256.HashData(Array.Empty<byte>()) : SHA256.HashData(t.DataStream));
            if (hash == e.Hash && t.Length == e.Size && good.Add(t.Name)) stored++; else bad.Add("differs: " + t.Name);
            tell(e.Size + 4096); });
        foreach (var n in all.Keys) if (!good.Contains(n)) bad.Add("missing: " + n);
        if (bad.Count > 0) throw new IOException($"{bad.Count} problems in the archive:\n" + string.Join("\n", bad.Take(20)));
        File.WriteAllText(Seal(root), $"archive {Digest(Archive(root))}\nmanifest {Digest(Manifest(root))}\n");
        return $"verified {all.Count} files: {stored} stored and {links} links, all matching the manifest";
    }

    public static string RemoveLoose(string root, string[] groups, int threads) {
        if (!File.Exists(Seal(root)) || File.ReadAllText(Seal(root)) != $"archive {Digest(Archive(root))}\nmanifest {Digest(Manifest(root))}\n") throw new IOException("The archive has not been verified, or it changed since. Run Verify first.");
        var all = Load(root).ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase); var tree = Walk(root, groups); var kept = new ConcurrentQueue<string>(); int gone = 0; var tell = Progress("removed", tree.Files.Count);
        Parallel.ForEach(tree.Files, new ParallelOptions { MaxDegreeOfParallelism = threads }, n => { var f = new FileInfo(Raw(root, n));
            if (all.TryGetValue(n, out var e) && f.Length == e.Size && f.LastWriteTimeUtc == e.Time) { if (f.IsReadOnly) f.IsReadOnly = false; f.Delete(); Interlocked.Increment(ref gone); } else kept.Enqueue(n); tell(1); });
        foreach (var l in tree.Links) Directory.Delete(Raw(root, l.Split('\t')[0]), false);       // The link only, never what it leads to.
        foreach (var d in tree.Folders.OrderByDescending(d => d.Length)) if (!Directory.EnumerateFileSystemEntries(Raw(root, d)).Any()) Directory.Delete(Raw(root, d), false);
        return $"removed {gone} loose files; kept {kept.Count} that are new or changed" + string.Concat(kept.Order().Take(10).Select(k => "\n  " + k));
    }

    public static string Restore(string root, string[] items) {
        var wanted = items.Select(i => i.Replace('\\', '/').Trim('/')).ToArray(); if (wanted.Length == 0) throw new ArgumentException("Name at least one item, such as work/analysis-tools.");
        bool Under(string n, string w) => n.Equals(w, StringComparison.OrdinalIgnoreCase) || n.StartsWith(w + "/", StringComparison.OrdinalIgnoreCase);
        var all = Load(root); var take = all.Where(e => wanted.Any(w => Under(e.Name, w))).ToList();
        foreach (var w in wanted) if (!take.Any(e => Under(e.Name, w))) throw new IOException("Not in the archive: " + w);
        var there = take.FirstOrDefault(e => File.Exists(Raw(root, e.Name))); if (there != null) throw new IOException("Already there, and never overwritten: " + there.Name);
        var byHash = take.GroupBy(e => e.Hash).ToDictionary(g => g.Key, g => g.ToList()); var hashOf = all.ToDictionary(e => e.Name, e => e.Hash, StringComparer.Ordinal); int made = 0;
        Read(root, t => {
            if (t.EntryType == TarEntryType.Directory) { var n = t.Name.TrimEnd('/'); if (wanted.Any(w => Under(n, w))) Directory.CreateDirectory(Raw(root, n)); return; }
            if (t.EntryType == TarEntryType.HardLink || !hashOf.TryGetValue(t.Name, out var h) || !byHash.Remove(h, out var places)) return;
            string first = null;
            foreach (var e in places) { var path = Raw(root, e.Name); Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (first == null) { using (var f = new FileStream(path, FileMode.CreateNew)) t.DataStream?.CopyTo(f); if (Digest(path) != h) throw new IOException("Damaged in the archive: " + e.Name); first = path; } else File.Copy(first, path);
                File.SetLastWriteTimeUtc(path, e.Time); made++; } });
        if (byHash.Count > 0) throw new IOException($"{byHash.Count} contents were not found in the archive"); return $"restored {made} files";
    }
}
'@
$root = (Resolve-Path -LiteralPath $Folder).Path
switch ($Step) {
    'Record' { [PackTool]::Record($root, $Groups, $Threads) }
    'Pack' { [PackTool]::Pack($root, $Groups, $Threads) }
    'Verify' { [PackTool]::Verify($root) }
    'RemoveLoose' { [PackTool]::RemoveLoose($root, $Groups, $Threads) }
    'Restore' { [PackTool]::Restore($root, ($Item -split ',').Trim()) }   # pwsh -File passes a list as one text
}
