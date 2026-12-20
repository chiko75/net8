using System.Net;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using IPTVChecker22.Models;

namespace IPTVChecker22.Services;

public static class M3uPlaylist
{
    private static readonly Regex AttributeRegex = new("(?<key>[A-Za-z0-9_-]+)\\s*=\\s*\"(?<value>[^\"]*)\"", RegexOptions.Compiled);

    public static List<IptvChannel> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var result = new List<IptvChannel>();
        IptvChannel? pending = null;
        using var reader = new StringReader(text.TrimStart('\uFEFF'));
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            line = line.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("#EXTINF", StringComparison.OrdinalIgnoreCase))
            {
                pending = ParseExtInf(line);
                continue;
            }
            if (line.StartsWith('#')) continue;
            if (!Uri.TryCreate(line, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps &&
                 !uri.Scheme.Equals("rtsp", StringComparison.OrdinalIgnoreCase) &&
                 !uri.Scheme.Equals("rtmp", StringComparison.OrdinalIgnoreCase)))
            {
                pending = null;
                continue;
            }
            var channel = pending ?? new IptvChannel();
            channel.Url = line;
            if (string.IsNullOrWhiteSpace(channel.Name)) channel.Name = line;
            result.Add(channel);
            pending = null;
        }
        return result;
    }

    public static string Write(IEnumerable<IptvChannel> channels)
    {
        var output = new StringBuilder();
        output.AppendLine("#EXTM3U");
        foreach (var channel in channels)
        {
            if (string.IsNullOrWhiteSpace(channel.Url)) continue;
            var line = new StringBuilder("#EXTINF:-1");
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in channel.Attributes)
            {
                if (string.IsNullOrWhiteSpace(pair.Key) || !keys.Add(pair.Key)) continue;
                line.Append(' ').Append(pair.Key).Append("=\"").Append(Escape(pair.Value)).Append('"');
            }
            Add(line, keys, "tvg-id", channel.TvgId);
            Add(line, keys, "tvg-name", channel.TvgName);
            Add(line, keys, "tvg-logo", channel.TvgLogo);
            Add(line, keys, "group-title", channel.GroupTitle);
            line.Append(',').Append(channel.Name);
            output.AppendLine(line.ToString());
            output.AppendLine(channel.Url);
        }
        return output.ToString();
    }

    private static IptvChannel ParseExtInf(string line)
    {
        var channel = new IptvChannel();
        var comma = FindNameSeparator(line);
        var metadata = comma >= 0 ? line[..comma] : line;
        channel.Name = comma >= 0 ? line[(comma + 1)..].Trim() : string.Empty;
        foreach (Match match in AttributeRegex.Matches(metadata))
        {
            var key = match.Groups["key"].Value;
            var value = WebUtility.HtmlDecode(match.Groups["value"].Value) ?? string.Empty;
            channel.Attributes[key] = value;
            switch (key.ToLowerInvariant())
            {
                case "tvg-id": channel.TvgId = value; break;
                case "tvg-name": channel.TvgName = value; break;
                case "tvg-logo": channel.TvgLogo = value; break;
                case "group-title": channel.GroupTitle = value; break;
            }
        }
        return channel;
    }

    private static int FindNameSeparator(string line)
    {
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            if (line[i] == '"') quoted = !quoted;
            else if (line[i] == ',' && !quoted) return i;
        }
        return -1;
    }

    private static void Add(StringBuilder line, ISet<string> keys, string key, string value)
    {
        if (keys.Contains(key) || string.IsNullOrWhiteSpace(value)) return;
        line.Append(' ').Append(key).Append("=\"").Append(Escape(value)).Append('"');
    }

    private static string Escape(string? value) => (value ?? string.Empty).Replace("&", "&amp;").Replace("\"", "&quot;").Replace("\r", " ").Replace("\n", " ");
}
