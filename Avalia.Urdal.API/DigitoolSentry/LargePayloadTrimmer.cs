using Sentry;
using System.Linq;

namespace Avalia.Urdal.API.DigitoolSentry
{
    /// <summary>
    /// Static helper to trim large extras and tags from error tracking events (GlitchTip/Sentry compatible).
    /// </summary>
    public static class LargePayloadTrimmer
    {
        private const int MaxValueLength = 1024;
    private const int MaxExtras = 50;
    private const int MaxTags = 25;

        public static void Trim(SentryEvent @event)
        {
            if (@event == null) return;

            if (@event.Extra?.Count > 0)
            {
                var ordered = @event.Extra.OrderBy(kv => kv.Key).ToList();
                int kept = 0;
                foreach (var kv in ordered)
                {
                    if (kept >= MaxExtras)
                    {
                        @event.SetExtra("_extra_truncated", ordered.Count - kept);
                        break;
                    }
                    if (kv.Value is string s && s.Length > MaxValueLength)
                        @event.SetExtra(kv.Key, s.Substring(0, MaxValueLength) + "...");
                    kept++;
                }
            }

            if (@event.Tags?.Count > 0)
            {
                var orderedTags = @event.Tags.OrderBy(kv => kv.Key).ToList();
                int kept = 0;
                foreach (var kv in orderedTags)
                {
                    if (kept >= MaxTags)
                    {
                        @event.SetTag("_tags_truncated", (orderedTags.Count - kept).ToString());
                        break;
                    }
                    var val = kv.Value;
                    if (!string.IsNullOrEmpty(val) && val.Length > 256)
                        @event.SetTag(kv.Key, val.Substring(0, 256) + "...");
                    kept++;
                }
            }
        }
    }
}
