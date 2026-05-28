using System;
using System.Collections.Generic;

namespace MakePay.Unity
{
    internal static class MakePayQueryParser
    {
        public static Dictionary<string, string> Parse(Uri uri)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            AddSegment(values, uri.Query);
            AddSegment(values, uri.Fragment);
            return values;
        }

        private static void AddSegment(Dictionary<string, string> values, string segment)
        {
            if (string.IsNullOrEmpty(segment))
            {
                return;
            }

            var normalized = segment.TrimStart('?', '#');
            var queryStart = normalized.IndexOf('?');
            if (queryStart >= 0)
            {
                normalized = normalized.Substring(queryStart + 1);
            }

            var pairs = normalized.Split('&');
            for (var i = 0; i < pairs.Length; i++)
            {
                var pair = pairs[i];
                if (string.IsNullOrEmpty(pair))
                {
                    continue;
                }

                var separator = pair.IndexOf('=');
                var key = separator >= 0 ? pair.Substring(0, separator) : pair;
                var value = separator >= 0 ? pair.Substring(separator + 1) : string.Empty;
                key = Decode(key);
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }

                values[key] = Decode(value);
            }
        }

        private static string Decode(string value)
        {
            return Uri.UnescapeDataString((value ?? string.Empty).Replace("+", " "));
        }
    }
}
