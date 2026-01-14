using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public record TraceFileInfo(string Name, string FullPath, long Length, DateTime Date, bool IsGzip);

    public interface ITraceStore
    {
        Task AppendAsync(TraceEvent evt, CancellationToken ct = default);
        Task<IReadOnlyList<TraceFileInfo>> ListFilesAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
        IAsyncEnumerable<string> ReadLinesAsync(TraceFileInfo file, long startOffset = 0, CancellationToken ct = default);
        string GetCursor(TraceFileInfo file, long offset);
        bool TryParseCursor(string cursor, out TraceFileInfo file, out long offset);
    }
}
