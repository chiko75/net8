using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using IPTV_Checker_2._0.Models;
using IPTVChecker.Recovery.Core.Checking;
using IPTVChecker.Recovery.Core.Models;
using CoreStatus = IPTVChecker.Recovery.Core.Models.ChannelStatus;
using UiCheckStatus = IPTV_Checker_2._0.Models.CheckStatus;

namespace IPTV_Checker_2._0;

/// <summary>
/// Интеграционный слой нового проверяющего ядра с исходной моделью WPF.
/// Старые данные/привязки остаются в исходной модели Channel.
/// </summary>
public partial class MainWindow
{
    private CancellationTokenSource _recoveryCheckCancellation;

    private async void RecoveryCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_recoveryCheckCancellation != null)
            return;

        var source = zmgeyXyM6H.Channels
            .Where(channel => channel.Status == Status.Unchecked)
            .ToList();

        if (source.Count == 0)
        {
            MessageBox.Show("Нет каналов со статусом Unchecked.", "IPTV Checker",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var settings = new RegistryStore();
        var options = new StreamCheckOptions
        {
            TimeoutMilliseconds = settings.Timeout > 0 ? settings.Timeout * 1000 : 8000,
            MaxConcurrency = settings.NumThreads > 0 ? settings.NumThreads : 5,
            RetryCount = settings.NumTries > 0 ? settings.NumTries : 1,
            UserAgent = string.IsNullOrWhiteSpace(settings.UserAgent)
                ? "IPTV-Checker/2.2"
                : settings.UserAgent,
            FallbackToGet = true
        };

        var originalByCore = new Dictionary<IptvChannel, Channel>();
        var coreChannels = new List<IptvChannel>(source.Count);
        foreach (var channel in source)
        {
            var coreChannel = new IptvChannel
            {
                Name = channel.Name ?? string.Empty,
                Url = channel.URL ?? string.Empty,
                GroupTitle = channel.GroupTag ?? string.Empty,
                TvgName = channel.TvgName ?? string.Empty,
                TvgLogo = channel.TvgLogo ?? string.Empty,
                TvgShift = channel.TvgShift ?? string.Empty,
                AspectRatio = channel.AspectRatio ?? string.Empty,
                EpgUrl = channel.Url_EPG ?? string.Empty
            };
            originalByCore.Add(coreChannel, channel);
            coreChannels.Add(coreChannel);
        }

        _recoveryCheckCancellation = new CancellationTokenSource();
        zmgeyXyM6H.CheckStatus = UiCheckStatus.Checking;
        zmgeyXyM6H.CheckedPercentage = 0;
        zmgeyXyM6H.Online_count = 0;
        zmgeyXyM6H.Offline_count = 0;
        btn_check.IsEnabled = false;

        var completed = 0;
        var progress = new Progress<IptvChannel>(checkedChannel =>
        {
            Channel original;
            if (!originalByCore.TryGetValue(checkedChannel, out original))
                return;

            original.Status = checkedChannel.Status == CoreStatus.Online
                ? Status.Online
                : Status.Offline;
            original.DateTime = DateTime.Now;

            completed++;
            zmgeyXyM6H.CheckedPercentage = (int)Math.Round(completed * 100.0 / coreChannels.Count);
            zmgeyXyM6H.Online_count = zmgeyXyM6H.Channels.Count(c => c.Status == Status.Online);
            zmgeyXyM6H.Offline_count = zmgeyXyM6H.Channels.Count(c => c.Status == Status.Offline);
        });

        try
        {
            using (var checker = new PlaylistStreamChecker(options))
            {
                await checker.CheckAsync(coreChannels, progress, _recoveryCheckCancellation.Token);
            }
            zmgeyXyM6H.CheckStatus = UiCheckStatus.Finished;
        }
        catch (OperationCanceledException)
        {
            zmgeyXyM6H.CheckStatus = UiCheckStatus.Stopped;
        }
        catch (Exception ex)
        {
            zmgeyXyM6H.CheckStatus = UiCheckStatus.Stopped;
            MessageBox.Show("Ошибка проверки IPTV: " + ex.Message, "IPTV Checker",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _recoveryCheckCancellation.Dispose();
            _recoveryCheckCancellation = null;
            btn_check.IsEnabled = zmgeyXyM6H.Channels.Count > 0;
            s7Hy9AwfM6();
        }
    }

    private void RecoveryStop_Click(object sender, RoutedEventArgs e)
    {
        if (_recoveryCheckCancellation == null)
            return;

        zmgeyXyM6H.CheckStatus = UiCheckStatus.Stopping;
        _recoveryCheckCancellation.Cancel();
    }
}
