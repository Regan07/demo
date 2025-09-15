using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(Avalia.Urdal.API.Filters.StaticTokenAuthFilter))]
    public class TracesController : ControllerBase
    {
        private readonly ITraceStore _store;
        private readonly IConfiguration _config;

        public TracesController(ITraceStore store, IConfiguration config)
        {
            _store = store;
            _config = config;
        }

        [HttpGet("files")]
        public async Task<IActionResult> Files([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null, CancellationToken ct = default)
        {
            var files = await _store.ListFilesAsync(from, to, ct);
            return Ok(files.Select(f => new { f.Name, f.Length, date = f.Date, gz = f.IsGzip }));
        }

        public record SearchQuery(DateTime? from, DateTime? to, string method, int? status, string pathContains, string user, string domain, int? minMs, int pageSize = 200, string cursor = null);

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] SearchQuery q, CancellationToken ct)
        {
            int pageSize = Math.Clamp(q.pageSize <= 0 ? 200 : q.pageSize, 1, 500);
            var files = await _store.ListFilesAsync(q.from, q.to, ct);

            // cursor support: continue within a file at offset
            TraceFileInfo startFile = null; long startOffset = 0;
            if (!string.IsNullOrEmpty(q.cursor) && _store.TryParseCursor(q.cursor, out var cf, out var off))
            {
                startFile = files.FirstOrDefault(f => f.FullPath == cf.FullPath) ?? cf;
                startOffset = off;
            }

            var results = new List<TraceEvent>(pageSize);
            string nextCursor = null;
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            foreach (var f in files)
            {
                if (startFile != null && f.FullPath != startFile.FullPath) continue; // skip until cursor file
                long offset = startFile != null ? startOffset : 0;
                await foreach (var line in _store.ReadLinesAsync(f, offset, ct))
                {
                    ct.ThrowIfCancellationRequested();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    TraceEvent ev;
                    try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); }
                    catch { continue; }
                    if (ev == null) continue;
                    if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                    if (q.status.HasValue && ev.status != q.status.Value) continue;
                    if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                    if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                    if (q.minMs.HasValue && ev.ms < q.minMs.Value) continue;

                    results.Add(ev);
                    if (results.Count >= pageSize)
                    {
                        // synthesize cursor: approximate by file and current file position not tracked; reuse offset + count
                        // Since we stream by lines, we will return cursor for this file's current length
                        var fi = new FileInfo(f.FullPath);
                        nextCursor = _store.GetCursor(f, fi.Length);
                        return Ok(new { items = results, nextCursor, file = f.Name });
                    }
                }
                startFile = null; // after finishing cursor file, proceed through next files
            }

            return Ok(new { items = results, nextCursor });
        }

        private enum PerfBand { fast, moderate, slow }
        private bool MatchesPerf(int ms, string perf)
        {
            if (string.IsNullOrEmpty(perf)) return true;
            // thresholds from config, defaults: moderate>=200ms, slow>=1000ms
            int moderate = _config.GetValue<int?>("Tracing:PerfThresholds:ModerateMs") ?? 200;
            int slow = _config.GetValue<int?>("Tracing:PerfThresholds:SlowMs") ?? 1000;
            PerfBand? band = perf?.ToLowerInvariant() switch
            {
                "fast" => PerfBand.fast,
                "moderate" => PerfBand.moderate,
                "slow" => PerfBand.slow,
                _ => null
            };
            if (band == null) return true;
            return band switch
            {
                PerfBand.fast => ms < moderate,
                PerfBand.moderate => ms >= moderate && ms < slow,
                PerfBand.slow => ms >= slow,
                _ => true
            };
        }

        public record TopQuery(string file, string domain = null, string method = null, int? status = null, string pathContains = null, string user = null, string perf = null, int n = 20);

        /// <summary>
        /// Returns top N slowest traces from a specific file (by file name), with optional filters.
        /// </summary>
        [HttpGet("top")]
        public async Task<IActionResult> Top([FromQuery] TopQuery q, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(q.file)) return BadRequest("file is required");
            int n = Math.Clamp(q.n <= 0 ? 20 : q.n, 1, 200);
            var files = await _store.ListFilesAsync(null, null, ct);
            var file = files.FirstOrDefault(f => string.Equals(f.Name, q.file, StringComparison.OrdinalIgnoreCase));
            if (file.Name == null) return NotFound("file not found");

            // Min-heap to track top N by ms
            var heap = new System.Collections.Generic.PriorityQueue<TraceEvent, int>();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            int matched = 0;

            await foreach (var line in _store.ReadLinesAsync(file, 0, ct))
            {
                ct.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(line)) continue;
                TraceEvent ev;
                try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); } catch { continue; }
                if (ev == null) continue;

                if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                if (q.status.HasValue && ev.status != q.status.Value) continue;
                if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                if (!MatchesPerf(ev.ms, q.perf)) continue;

                matched++;
                if (heap.Count < n)
                {
                    heap.Enqueue(ev, ev.ms);
                }
                else if (heap.TryPeek(out var _, out var minMs) && ev.ms > minMs)
                {
                    heap.Dequeue();
                    heap.Enqueue(ev, ev.ms);
                }
            }

            // Drain heap to list sorted by ms desc
            var items = new List<TraceEvent>(heap.Count);
            while (heap.Count > 0)
            {
                heap.TryDequeue(out var ev, out _);
                if (ev != null) items.Add(ev);
            }
            items.Reverse(); // because min-heap dequeues from smallest -> largest

            return Ok(new { file = file.Name, count = items.Count, matched, items });
        }

        public record FileQuery(string file, string domain = null, string method = null, int? status = null, string pathContains = null, string user = null, string perf = null, string sortBy = "ms", string sortDir = "desc", int page = 1, int pageSize = 20);

        /// <summary>
        /// Returns a paged, sorted list of traces from a specific file name.
        /// </summary>
        [HttpGet("query")]
        public async Task<IActionResult> Query([FromQuery] FileQuery q, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(q.file)) return BadRequest("file is required");
            int pageSize = Math.Clamp(q.pageSize <= 0 ? 20 : q.pageSize, 1, 500);
            int page = q.page <= 0 ? 1 : q.page;
            var files = await _store.ListFilesAsync(null, null, ct);
            var file = files.FirstOrDefault(f => string.Equals(f.Name, q.file, StringComparison.OrdinalIgnoreCase));
            if (file.Name == null) return NotFound("file not found");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            bool desc = !string.Equals(q.sortDir, "asc", StringComparison.OrdinalIgnoreCase);
            string sortKey = q.sortBy?.ToLowerInvariant();

            // Optimized path for timestamp sort: avoid materializing entire file; keep memory O(pageSize) or O(skip+pageSize) for desc
            if (string.IsNullOrEmpty(sortKey) || sortKey == "ts")
            {
                int totalMatched = 0;
                int skip = (page - 1) * pageSize;
                var pageItems = new List<TraceEvent>(pageSize);

                if (!desc)
                {
                    // ts ascending assumed equals file order
                    await foreach (var line in _store.ReadLinesAsync(file, 0, ct))
                    {
                        ct.ThrowIfCancellationRequested();
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        TraceEvent ev;
                        try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); } catch { continue; }
                        if (ev == null) continue;
                        if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                        if (q.status.HasValue && ev.status != q.status.Value) continue;
                        if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                        if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                        if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                        if (!MatchesPerf(ev.ms, q.perf)) continue;

                        totalMatched++;
                        if (totalMatched <= skip) continue;
                        if (pageItems.Count < pageSize) pageItems.Add(ev);
                    }
                    return Ok(new { file = file.Name, total = totalMatched, page, pageSize, items = pageItems });
                }
                else
                {
                    // ts descending: keep a rolling window of last (skip + pageSize) matched items
                    int window = skip + pageSize;
                    var queue = new System.Collections.Generic.Queue<TraceEvent>(Math.Min(window, pageSize * 2));
                    await foreach (var line in _store.ReadLinesAsync(file, 0, ct))
                    {
                        ct.ThrowIfCancellationRequested();
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        TraceEvent ev;
                        try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); } catch { continue; }
                        if (ev == null) continue;
                        if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                        if (q.status.HasValue && ev.status != q.status.Value) continue;
                        if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                        if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                        if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                        if (!MatchesPerf(ev.ms, q.perf)) continue;

                        totalMatched++;
                        if (window > 0)
                        {
                            queue.Enqueue(ev);
                            if (queue.Count > window) queue.Dequeue();
                        }
                    }
                    // Now queue holds last (skip+pageSize) matched in asc order; take last pageSize and reverse to desc
                    var arr = queue.ToArray();
                    int start = Math.Max(0, arr.Length - pageSize);
                    for (int i = arr.Length - 1; i >= start; i--)
                    {
                        pageItems.Add(arr[i]);
                    }
                    return Ok(new { file = file.Name, total = totalMatched, page, pageSize, items = pageItems });
                }
            }

            // Non-timestamp sorting
            // Fast path: sort by ms desc on first page -> use min-heap (O(n log k), O(k) memory)
            if (sortKey == "ms" && desc && page == 1)
            {
                int matched = 0;
                var heap = new System.Collections.Generic.PriorityQueue<TraceEvent, int>();
                await foreach (var line in _store.ReadLinesAsync(file, 0, ct))
                {
                    ct.ThrowIfCancellationRequested();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    TraceEvent ev;
                    try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); } catch { continue; }
                    if (ev == null) continue;
                    if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                    if (q.status.HasValue && ev.status != q.status.Value) continue;
                    if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                    if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!MatchesPerf(ev.ms, q.perf)) continue;
                    matched++;
                    if (heap.Count < pageSize) heap.Enqueue(ev, ev.ms);
                    else if (heap.TryPeek(out var _, out var minMs) && ev.ms > minMs)
                    {
                        heap.Dequeue();
                        heap.Enqueue(ev, ev.ms);
                    }
                }
                var items = new List<TraceEvent>(heap.Count);
                while (heap.Count > 0)
                {
                    heap.TryDequeue(out var ev, out _);
                    if (ev != null) items.Add(ev);
                }
                items = items.OrderByDescending(e => e.ms).ToList();
                return Ok(new { file = file.Name, total = matched, page, pageSize, items });
            }

            // Fallback: materialize and sort
            var list = new List<TraceEvent>(Math.Min(pageSize * 8, 8000));
            await foreach (var line in _store.ReadLinesAsync(file, 0, ct))
            {
                ct.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(line)) continue;
                TraceEvent ev;
                try { ev = JsonSerializer.Deserialize<TraceEvent>(line, options); } catch { continue; }
                if (ev == null) continue;
                if (q.method != null && !string.Equals(ev.method, q.method, StringComparison.OrdinalIgnoreCase)) continue;
                if (q.status.HasValue && ev.status != q.status.Value) continue;
                if (!string.IsNullOrEmpty(q.pathContains) && (ev.path == null || ev.path.IndexOf(q.pathContains, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                if (!string.IsNullOrEmpty(q.user) && !string.Equals(ev.user, q.user, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(q.domain) && !string.Equals(ev.domain, q.domain, StringComparison.OrdinalIgnoreCase)) continue;
                if (!MatchesPerf(ev.ms, q.perf)) continue;
                list.Add(ev);
            }

            list = sortKey switch
            {
                "ms" => desc ? list.OrderByDescending(e => e.ms).ToList() : list.OrderBy(e => e.ms).ToList(),
                "path" => desc ? list.OrderByDescending(e => e.path).ToList() : list.OrderBy(e => e.path).ToList(),
                _ => desc ? list.OrderByDescending(e => e.ms).ToList() : list.OrderBy(e => e.ms).ToList(),
            };

            int totalNonTs = list.Count;
            int skipNonTs = (page - 1) * pageSize;
            var pageItemsNonTs = skipNonTs >= totalNonTs ? new List<TraceEvent>() : list.Skip(skipNonTs).Take(pageSize).ToList();
            return Ok(new { file = file.Name, total = totalNonTs, page, pageSize, items = pageItemsNonTs });
        }
    }
}
