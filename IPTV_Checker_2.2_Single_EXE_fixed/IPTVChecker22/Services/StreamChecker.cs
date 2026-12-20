using System.Diagnostics;
using System.Net;
using System.Net.Http;
using IPTVChecker22.Models;

namespace IPTVChecker22.Services;

public sealed class StreamChecker : IDisposable
{
    private readonly HttpClient _http;
    private readonly int _timeoutMs;
    private readonly int _retryCount;
    private readonly bool _fallbackToGet;

    public StreamChecker(int timeoutMs = 8000, int retryCount = 1, string? userAgent = null, bool fallbackToGet = true)
    {
        _timeoutMs = Math.Clamp(timeoutMs, 500, 120_000);
        _retryCount = Math.Clamp(retryCount, 1, 10);
        _fallbackToGet = fallbackToGet;
        var handler = new HttpClientHandler { AllowAutoRedirect = true, AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate };
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromMilliseconds(_timeoutMs) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(string.IsNullOrWhiteSpace(userAgent) ? "IPTVChecker/2.2" : userAgent);
    }

    public async Task CheckAsync(IptvChannel channel, CancellationToken token)
    {
        if (!Uri.TryCreate(channel.Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            channel.Status = ChannelStatus.Offline;
            channel.LastResult = "Неподдерживаемый URL: проверяются HTTP и HTTPS";
            return;
        }

        var watch = Stopwatch.StartNew();
        string? lastError = null;
        for (var attempt = 0; attempt < _retryCount; attempt++)
        {
            token.ThrowIfCancellationRequested();
            try
            {
                using var head = new HttpRequestMessage(HttpMethod.Head, uri);
                using var response = await _http.SendAsync(head, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
                if (_fallbackToGet && (response.StatusCode == HttpStatusCode.MethodNotAllowed || response.StatusCode == HttpStatusCode.NotImplemented))
                {
                    using var get = new HttpRequestMessage(HttpMethod.Get, uri);
                    using var getResponse = await _http.SendAsync(get, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
                    SetFromStatus(channel, getResponse.StatusCode, watch.ElapsedMilliseconds);
                }
                else
                {
                    SetFromStatus(channel, response.StatusCode, watch.ElapsedMilliseconds);
                }
                if (channel.Status == ChannelStatus.Online) return;
                lastError = channel.LastResult;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception ex) { lastError = ex.Message; }
            if (attempt + 1 < _retryCount) await Task.Delay(250, token).ConfigureAwait(false);
        }
        channel.Status = ChannelStatus.Offline;
        channel.LastResult = $"{lastError ?? "Нет ответа"} ({watch.ElapsedMilliseconds} мс)";
    }

    private static void SetFromStatus(IptvChannel channel, HttpStatusCode status, long elapsed)
    {
        var code = (int)status;
        channel.Status = code is >= 200 and < 400 ? ChannelStatus.Online : ChannelStatus.Offline;
        channel.LastResult = $"HTTP {code} — {status} ({elapsed} мс)";
    }

    public void Dispose() => _http.Dispose();
}
