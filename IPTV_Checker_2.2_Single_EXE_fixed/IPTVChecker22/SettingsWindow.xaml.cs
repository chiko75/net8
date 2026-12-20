using System.Windows;

namespace IPTVChecker22;

public partial class SettingsWindow : Window
{
    public int Threads { get; private set; }
    public int TimeoutMilliseconds { get; private set; }
    public int Retries { get; private set; }
    public string UserAgent { get; private set; } = "IPTVChecker/2.2";
    public string VlcPath { get; private set; } = string.Empty;

    public SettingsWindow(int threads, int timeoutMilliseconds, int retries, string userAgent, string vlcPath)
    {
        InitializeComponent();
        ThreadsBox.Text = threads.ToString();
        TimeoutBox.Text = timeoutMilliseconds.ToString();
        RetriesBox.Text = retries.ToString();
        UserAgentBox.Text = userAgent;
        VlcPathBox.Text = vlcPath;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(ThreadsBox.Text, out var threads) || threads is < 1 or > 128 ||
            !int.TryParse(TimeoutBox.Text, out var timeout) || timeout is < 500 or > 120000 ||
            !int.TryParse(RetriesBox.Text, out var retries) || retries is < 1 or > 10)
        {
            MessageBox.Show("Проверьте параметры: потоки 1–128, тайм-аут 500–120000 мс, попытки 1–10.", "Настройки", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Threads = threads;
        TimeoutMilliseconds = timeout;
        Retries = retries;
        UserAgent = string.IsNullOrWhiteSpace(UserAgentBox.Text) ? "IPTVChecker/2.2" : UserAgentBox.Text.Trim();
        VlcPath = VlcPathBox.Text.Trim();
        DialogResult = true;
    }
}
