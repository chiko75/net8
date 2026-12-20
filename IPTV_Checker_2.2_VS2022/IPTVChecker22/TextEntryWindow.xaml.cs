using System.Windows;

namespace IPTVChecker22;

public partial class TextEntryWindow : Window
{
    public string Value => InputBox.Text;

    public TextEntryWindow(string title, string prompt)
    {
        InitializeComponent();
        Title = title;
        PromptText.Text = prompt;
    }

    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
