using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Data;
using Microsoft.Win32;
using IPTVChecker22.Models;
using IPTVChecker22.Services;

namespace IPTVChecker22;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<IptvChannel> _channels = new();
    private readonly ICollectionView _view;
    private CancellationTokenSource? _checkCancellation;
    private AppSettings _settings;
    private int _checked;

    public MainWindow()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
        _view = CollectionViewSource.GetDefaultView(_channels);
        _view.Filter = FilterChannel;
        ChannelsGrid.ItemsSource = _view;
        UpdateCounters();
    }

    private bool FilterChannel(object item)
    {
        if (item is not IptvChannel channel) return false;
        var query = SearchBox?.Text?.Trim();
        if (!string.IsNullOrEmpty(query) &&
            !channel.Name.Contains(query, StringComparison.OrdinalIgnoreCase) &&
            !channel.Url.Contains(query, StringComparison.OrdinalIgnoreCase) &&
            !channel.GroupTitle.Contains(query, StringComparison.OrdinalIgnoreCase)) return false;

        var selected = (StatusFilter?.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString();
        return selected switch
        {
            "Online" => channel.Status == ChannelStatus.Online,
            "Offline" => channel.Status == ChannelStatus.Offline,
            "Unchecked" => channel.Status == ChannelStatus.Unchecked,
            _ => true
        };
    }

    private void RefreshView()
    {
        _view.Refresh();
        UpdateCounters();
    }

    private void UpdateCounters()
    {
        TotalText.Text = $"Каналов: {_channels.Count}";
        OnlineText.Text = $"Online: {_channels.Count(c => c.Status == ChannelStatus.Online)}";
        OfflineText.Text = $"Offline: {_channels.Count(c => c.Status == ChannelStatus.Offline)}";
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "M3U playlist (*.m3u;*.m3u8)|*.m3u;*.m3u8|All files (*.*)|*.*", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var parsed = M3uPlaylist.Parse(File.ReadAllText(dialog.FileName));
            _channels.Clear();
            foreach (var channel in parsed) _channels.Add(channel);
            RefreshView();
            ProgressText.Text = $"Загружено: {parsed.Count}";
        }
        catch (Exception ex) { ShowError("Не удалось открыть плейлист", ex); }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "M3U8 playlist (*.m3u8)|*.m3u8|M3U playlist (*.m3u)|*.m3u", DefaultExt = ".m3u8", AddExtension = true };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dialog.FileName, M3uPlaylist.Write(_channels), new System.Text.UTF8Encoding(false));
            ProgressText.Text = "Плейлист сохранён";
        }
        catch (Exception ex) { ShowError("Не удалось сохранить плейлист", ex); }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new TextEntryWindow("Добавление URL", "Вставьте URL потоков или содержимое M3U. Каждый URL — с новой строки:")
        {
            Owner = this
        };
        if (dialog.ShowDialog() != true) return;
        var text = dialog.Value.Trim();
        if (text.Length == 0) return;
        var added = M3uPlaylist.Parse(text);
        if (added.Count == 0)
        {
            foreach (var line in text.Split(new[] { '\r', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (Uri.TryCreate(line, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" or "rtsp" or "rtmp")
                    added.Add(new IptvChannel { Name = line, Url = line });
            }
        }
        foreach (var channel in added) _channels.Add(channel);
        RefreshView();
        ProgressText.Text = $"Добавлено: {added.Count}";
    }

    private async void Check_Click(object sender, RoutedEventArgs e)
    {
        if (_checkCancellation is not null) return;
        var pending = _channels.Where(c => c.Status == ChannelStatus.Unchecked).ToList();
        if (pending.Count == 0)
        {
            MessageBox.Show(this, "Нет каналов со статусом Unchecked.", "IPTV Checker", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _checkCancellation = new CancellationTokenSource();
        var token = _checkCancellation.Token;
        CheckButton.IsEnabled = false;
        StopButton.IsEnabled = true;
        CheckProgress.Value = 0;
        _checked = 0;
        ProgressText.Text = $"Проверка 0/{pending.Count}";
        using var semaphore = new SemaphoreSlim(_settings.Threads, _settings.Threads);
        using var checker = new StreamChecker(_settings.TimeoutMilliseconds, _settings.Retries, _settings.UserAgent);
        IProgress<IptvChannel> progress = new Progress<IptvChannel>(_ =>
        {
            _checked++;
            CheckProgress.Value = _checked * 100.0 / pending.Count;
            ProgressText.Text = $"Проверка {_checked}/{pending.Count}";
            RefreshView();
        });

        try
        {
            var tasks = pending.Select(async channel =>
            {
                await semaphore.WaitAsync(token);
                try
                {
                    await checker.CheckAsync(channel, token);
                    progress.Report(channel);
                }
                finally
                {
                    semaphore.Release();
                }
            });
            await Task.WhenAll(tasks);
            ProgressText.Text = $"Завершено: {_checked}/{pending.Count}";
        }
        catch (OperationCanceledException) { ProgressText.Text = $"Остановлено: {_checked}/{pending.Count}"; }
        catch (Exception ex) { ShowError("Ошибка проверки IPTV", ex); ProgressText.Text = "Ошибка проверки"; }
        finally
        {
            _checkCancellation.Dispose();
            _checkCancellation = null;
            CheckButton.IsEnabled = true;
            StopButton.IsEnabled = false;
            RefreshView();
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e) => _checkCancellation?.Cancel();

    private void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        var selected = ChannelsGrid.SelectedItems.Cast<IptvChannel>().ToList();
        foreach (var channel in selected) _channels.Remove(channel);
        RefreshView();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (_checkCancellation is not null) { MessageBox.Show(this, "Сначала остановите проверку."); return; }
        if (MessageBox.Show(this, "Удалить все каналы из списка?", "Очистка", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _channels.Clear();
        RefreshView();
        ProgressText.Text = "Список очищен";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SettingsWindow(_settings.Threads, _settings.TimeoutMilliseconds, _settings.Retries, _settings.UserAgent, _settings.VlcPath) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _settings.Threads = dialog.Threads;
        _settings.TimeoutMilliseconds = dialog.TimeoutMilliseconds;
        _settings.Retries = dialog.Retries;
        _settings.UserAgent = dialog.UserAgent;
        _settings.VlcPath = dialog.VlcPath;
        _settings.Save();
        ProgressText.Text = "Настройки сохранены";
    }

    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) { if (IsLoaded) _view.Refresh(); }
    private void StatusFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) { if (IsLoaded) _view.Refresh(); }

    private void ChannelsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (ChannelsGrid.SelectedItem is not IptvChannel channel) return;
        try
        {
            if (!string.IsNullOrWhiteSpace(_settings.VlcPath) && File.Exists(_settings.VlcPath))
                Process.Start(new ProcessStartInfo(_settings.VlcPath, $"\"{channel.Url}\"") { UseShellExecute = false });
            else
                Process.Start(new ProcessStartInfo(channel.Url) { UseShellExecute = true });
        }
        catch (Exception ex) { ShowError("Не удалось запустить воспроизведение", ex); }
    }

    private static void ShowError(string title, Exception ex) => MessageBox.Show(title + ":\n" + ex.Message, "IPTV Checker 2.2", MessageBoxButton.OK, MessageBoxImage.Error);

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_checkCancellation is not null)
        {
            _checkCancellation.Cancel();
            e.Cancel = true;
            ProgressText.Text = "Останавливаю проверку — закройте окно после завершения";
            return;
        }
        base.OnClosing(e);
    }

    private sealed class AppSettings
    {
        public AppSettings() { }
        public int Threads { get; set; } = 8;
        public int TimeoutMilliseconds { get; set; } = 8000;
        public int Retries { get; set; } = 1;
        public string UserAgent { get; set; } = "IPTVChecker/2.2";
        public string VlcPath { get; set; } = string.Empty;
        private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "IPTVChecker22", "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new AppSettings();
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
            }
            catch { return new AppSettings(); }
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
