using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services
{
    public class FileTraceStore : ITraceStore
    {
        private readonly string _root;
        private readonly JsonSerializerOptions _json;

        public FileTraceStore(IConfiguration configuration)
        {
            _root = configuration["Tracing:FolderPath"] ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Urdal", "traces");
            Directory.CreateDirectory(_root);
            _json = new JsonSerializerOptions
            {
                WriteIndented = false,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public async Task AppendAsync(TraceEvent evt, CancellationToken ct = default)
        {
            var utc = evt.ts.ToUniversalTime();
            string dir = Path.Combine(_root, utc.Year.ToString("0000"), utc.Month.ToString("00"));
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, $"trace-{utc:yyyy-MM-dd}.ndjson");
            var json = JsonSerializer.Serialize(evt, _json);
            var line = json + "\n";
            var bytes = Encoding.UTF8.GetBytes(line);
            using var fs = new FileStream(file, FileMode.Append, FileAccess.Write, FileShare.Read, 64 * 1024, useAsync: true);
            await fs.WriteAsync(bytes.AsMemory(0, bytes.Length), ct);
        }

        public async Task<IReadOnlyList<TraceFileInfo>> ListFilesAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
        {
            var list = new List<TraceFileInfo>();
            var root = new DirectoryInfo(_root);
            if (!root.Exists) return list;
            var fromDate = from?.Date;
            var toDate = to?.Date;
            foreach (var yearDir in root.EnumerateDirectories())
            {
                foreach (var monthDir in yearDir.EnumerateDirectories())
                {
                    foreach (var f in monthDir.EnumerateFiles("trace-*.ndjson*") )
                    {
                        var name = f.Name;
                        // Expected: trace-YYYY-MM-DD.ndjson or .ndjson.gz
                        if (name.Length < 21) continue;
                        var datePart = name.Substring(6, 10); // YYYY-MM-DD
                        if (!DateTime.TryParseExact(datePart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var d))
                            continue;
                        var dDate = d.Date;
                        if (fromDate.HasValue && dDate < fromDate.Value) continue;
                        if (toDate.HasValue && dDate > toDate.Value) continue;
                        bool gz = f.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".ndjson.gz", StringComparison.OrdinalIgnoreCase);
                        list.Add(new TraceFileInfo(f.Name, f.FullName, f.Length, dDate, gz));
                    }
                }
            }
            list.Sort((a,b) => a.Date.CompareTo(b.Date));
            return await Task.FromResult(list);
        }

        public async IAsyncEnumerable<string> ReadLinesAsync(TraceFileInfo file, long startOffset = 0, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
        {
            if (!File.Exists(file.FullPath)) yield break;
            if (file.IsGzip || file.FullPath.EndsWith(".gz", StringComparison.OrdinalIgnoreCase))
            {
                using var fs = new FileStream(file.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var gz = new GZipStream(fs, CompressionMode.Decompress);
                using var sr = new StreamReader(gz, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 64 * 1024);
                while (!sr.EndOfStream)
                {
                    ct.ThrowIfCancellationRequested();
                    var line = await sr.ReadLineAsync();
                    if (line == null) yield break;
                    yield return line;
                }
                yield break;
            }
            using (var fs = new FileStream(file.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize: 64 * 1024, useAsync: true))
            {
                if (startOffset > 0 && startOffset < fs.Length)
                {
                    fs.Seek(startOffset, SeekOrigin.Begin);
                    // skip partial line
                    await SkipUntilNewline(fs, ct);
                }
                using var sr = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 64 * 1024, leaveOpen: true);
                while (!sr.EndOfStream)
                {
                    ct.ThrowIfCancellationRequested();
                    var line = await sr.ReadLineAsync();
                    if (line == null) yield break;
                    yield return line;
                }
            }
        }

        private static async Task SkipUntilNewline(Stream s, CancellationToken ct)
        {
            var buf = ArrayPool<byte>.Shared.Rent(4096);
            try
            {
                while (true)
                {
                    int n = await s.ReadAsync(buf.AsMemory(0, buf.Length), ct);
                    if (n <= 0) return;
                    for (int i = 0; i < n; i++)
                    {
                        if (buf[i] == (byte)'\n')
                        {
                            // We read n bytes; stream position advanced by n. Seek back the unread tail after newline.
                            int remaining = n - i - 1;
                            if (remaining > 0 && s.CanSeek)
                            {
                                s.Seek(-remaining, SeekOrigin.Current);
                            }
                            return;
                        }
                    }
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buf);
            }
        }

        public string GetCursor(TraceFileInfo file, long offset) => Convert.ToBase64String(Encoding.UTF8.GetBytes($"{file.FullPath}|{offset}"));

        public bool TryParseCursor(string cursor, out TraceFileInfo file, out long offset)
        {
            file = null; offset = 0;
            try
            {
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cursor ?? string.Empty));
                var parts = decoded.Split('|');
                if (parts.Length != 2) return false;
                if (!long.TryParse(parts[1], out offset)) return false;
                var fi = new FileInfo(parts[0]);
                if (!fi.Exists) return false;
                bool gz = fi.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) || fi.Name.EndsWith(".ndjson.gz", StringComparison.OrdinalIgnoreCase);
                // try infer date from name
                DateTime d = DateTime.MinValue;
                var name = fi.Name;
                if (name.StartsWith("trace-") && name.Length >= 21)
                {
                    var datePart = name.Substring(6, 10);
                    DateTime.TryParseExact(datePart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out d);
                    d = d.Date;
                }
                file = new TraceFileInfo(fi.Name, fi.FullName, fi.Length, d, gz);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
