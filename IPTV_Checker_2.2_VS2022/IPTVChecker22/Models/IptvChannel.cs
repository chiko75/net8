using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IPTVChecker22.Models;

public sealed class IptvChannel : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _url = string.Empty;
    private string _groupTitle = string.Empty;
    private string _tvgId = string.Empty;
    private string _tvgName = string.Empty;
    private string _tvgLogo = string.Empty;
    private ChannelStatus _status;
    private string _lastResult = string.Empty;

    public string Name { get => _name; set => Set(ref _name, value); }
    public string Url { get => _url; set => Set(ref _url, value); }
    public string GroupTitle { get => _groupTitle; set => Set(ref _groupTitle, value); }
    public string TvgId { get => _tvgId; set => Set(ref _tvgId, value); }
    public string TvgName { get => _tvgName; set => Set(ref _tvgName, value); }
    public string TvgLogo { get => _tvgLogo; set => Set(ref _tvgLogo, value); }
    public ChannelStatus Status { get => _status; set => Set(ref _status, value); }
    public string LastResult { get => _lastResult; set => Set(ref _lastResult, value); }
    public Dictionary<string, string> Attributes { get; } = new(StringComparer.OrdinalIgnoreCase);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
