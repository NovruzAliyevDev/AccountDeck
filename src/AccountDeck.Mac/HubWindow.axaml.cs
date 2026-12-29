using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AccountDeck.Mac;

/// <summary>The hub: conversations, storage and project groups for every account and space.</summary>
public partial class HubWindow : Window
{
    public HubWindow() => InitializeComponent(); // designer

    public HubWindow(HubViewModel vm) : this()
    {
        DataContext = vm;
        Icon = AppIcon.Window(64);
        Opened += async (_, _) =>
        {
            SearchBox.Focus();
            await vm.LoadAsync();
        };
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
