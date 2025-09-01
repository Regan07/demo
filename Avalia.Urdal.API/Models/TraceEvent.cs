using System;

namespace Avalia.Urdal.API.Models
{
    // Flat, serialization-friendly trace event for NDJSON lines
    public class TraceEvent
    {
        public DateTime ts { get; set; }           // UTC timestamp
        public string method { get; set; }
        public string path { get; set; }
        public string ctrl { get; set; }
        public string action { get; set; }
        public int status { get; set; }
        public int ms { get; set; }
    public string perf { get; set; }           // performance bucket
        public string domain { get; set; }
        public string user { get; set; }
        public string traceId { get; set; }
        public string @params { get; set; }        // truncated simple params
    }
}
