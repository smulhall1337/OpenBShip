using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace OpenBShip
{
    // Reader for the single-volume InstallShield 0x01000004 cabinet on the
    // supported disc. Setup checks the cabinet's SHA-256 before opening it.
    public sealed class DiscCabinet
    {
        private const int BlockSize = 10240;
        private const int RecordSize = 42;
        private static readonly byte[] BlockEnd = { 0, 0, 255, 255 };
        private readonly byte[] bytes;
        private readonly Dictionary<string, Entry> files =
            new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

        private sealed class Entry
        {
            public string Name;
            public int Expanded;
            public int Packed;
            public int Offset;
        }

        public DiscCabinet(byte[] bytes)
        {
            this.bytes = bytes;
            if (Number(0) != 0x28635349 || Number(4) != 0x01000004)
                throw Invalid("Unsupported cabinet signature or version.");

            int descriptor = Number(12);
            int data = Number(20);
            if (descriptor < 24 || descriptor > data - 44 || data > bytes.Length)
                throw Invalid("Invalid cabinet descriptor.");
            int table = Relative(descriptor, Number(descriptor + 12), data);
            int directories = Number(descriptor + 28);
            int records = Number(descriptor + 40);
            if (directories == 0 || records == 0 || (long)directories + records > (data - table) / 4)
                throw Invalid("Invalid cabinet table size.");

            var folders = new string[directories];
            for (int i = 0; i < directories; i++)
            {
                folders[i] = ReadName(table, Number(table + 4 * i), data);
                if (folders[i].Length > 0)
                    foreach (string part in folders[i].Split('\\'))
                        CheckName(part);
            }

            for (int i = 0; i < records; i++)
            {
                int record = Relative(table, Number(table + 4 * (directories + i)), data);
                if (record > data - RecordSize)
                    throw Invalid("Truncated cabinet record.");
                int flags = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(record + 8, 2));
                if (flags == 8)
                    continue; // Entries with no payload on this disc.
                if (flags != 4)
                    throw Invalid("Unsupported cabinet file flags.");

                string name = ReadName(table, Number(record), data);
                CheckName(name);
                int folder = Number(record + 4);
                if (folder >= folders.Length)
                    throw Invalid("Invalid cabinet directory index.");
                string path = folders[folder].Length == 0 ? name : folders[folder] + "\\" + name;
                var entry = new Entry {
                    Name = path,
                    Expanded = Number(record + 10),
                    Packed = Number(record + 14),
                    Offset = Number(record + 38)
                };
                if (entry.Offset < data || entry.Offset > bytes.Length - entry.Packed ||
                    (entry.Expanded + (long)BlockSize - 1) / BlockSize > entry.Packed / BlockEnd.Length)
                    throw Invalid("Invalid cabinet payload for " + path);
                if (!files.TryAdd(path, entry))
                    throw Invalid("Duplicate cabinet path: " + path);
            }
        }

        public IEnumerable<string> FileNames => files.Keys;

        public string FileHash(string name)
        {
            if (!files.TryGetValue(name, out Entry entry))
                throw Invalid("Required file missing from cabinet: " + name);
            using var output = new MemoryStream();
            Expand(entry, output);
            output.Position = 0;
            return Convert.ToHexString(SHA256.HashData(output));
        }

        public void Extract(string destination, string replacedLibrary)
        {
            foreach (Entry entry in files.Values)
            {
                if (string.Equals(entry.Name, replacedLibrary, StringComparison.OrdinalIgnoreCase))
                    continue;
                string path = Path.Combine(destination, entry.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                Expand(entry, output);
            }
        }

        private void Expand(Entry entry, Stream output)
        {
            var buffer = new byte[BlockSize + 1];
            int start = entry.Offset;
            int limit = start + entry.Packed;
            int remaining = entry.Expanded;
            while (remaining > 0)
            {
                int length = Math.Min(remaining, BlockSize);
                int end = FindBlockEnd(start, limit, buffer, length);
                if (end < 0)
                    throw Invalid("Cannot expand cabinet block in " + entry.Name);
                output.Write(buffer, 0, length);
                remaining -= length;
                start = end;
            }
            if (start != limit)
                throw Invalid("Unexpected trailing cabinet data in " + entry.Name);
        }

        private int FindBlockEnd(int start, int limit, byte[] buffer, int length)
        {
            int search = start;
            while (search <= limit - BlockEnd.Length)
            {
                int offset = bytes.AsSpan(search, limit - search).IndexOf(BlockEnd);
                if (offset < 0)
                    break;
                int marker = search + offset;
                int end = marker + BlockEnd.Length;
                // A marker may also appear inside the compressed data. Test the
                // candidate against the length of the independent deflate block.
                using var input = new MemoryStream(bytes, start, end - start, false);
                using var inflater = new DeflateStream(input, CompressionMode.Decompress);
                try
                {
                    if (inflater.ReadAtLeast(buffer.AsSpan(0, length + 1), length + 1, false) == length)
                        return end;
                }
                catch (InvalidDataException)
                {
                    // Continue to the next candidate within the file's extent.
                }
                search = marker + 1;
            }
            return -1;
        }

        private int Number(int offset)
        {
            if (offset < 0 || offset > bytes.Length - 4)
                throw Invalid("Truncated cabinet field.");
            int number = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset, 4));
            if (number < 0)
                throw Invalid("Cabinet field is out of range.");
            return number;
        }

        private static int Relative(int start, int offset, int limit)
        {
            if (start >= limit || offset >= limit - start)
                throw Invalid("Invalid cabinet offset.");
            return start + offset;
        }

        private string ReadName(int table, int offset, int data)
        {
            int start = Relative(table, offset, data);
            int end = Array.IndexOf(bytes, (byte)0, start, data - start);
            if (end < 0)
                throw Invalid("Unterminated cabinet name.");
            return Encoding.Latin1.GetString(bytes, start, end - start);
        }

        private static void CheckName(string name)
        {
            if (name.Length == 0 || name.EndsWith('.') || name.EndsWith(' ') ||
                name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains('\\') ||
                name.Contains('/') || name.Contains(':'))
                throw Invalid("Invalid cabinet path component: " + name);
        }

        private static InvalidDataException Invalid(string message) => new InvalidDataException(message);
    }
}
