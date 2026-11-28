using AccountDeck.Core;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AccountDeck.Mac;

/// <summary>The spaces guide. Closes with true when the user finished it (Start or Save).</summary>
public partial class SpacesWindow : Window
{
    private readonly SpacesViewModel _vm = null!;
    private bool? _result;

    public SpacesWindow() => InitializeComponent(); // designer

    public SpacesWindow(SpacesViewModel vm) : this()
    {
        _vm = vm;
        DataContext = vm;
        Icon = AppIcon.Window(64);
    }

    /// <summary>Shows as a modal dialog; true when the user finished the guide.</summary>
    public new async Task<bool> ShowDialog(Window owner)
    {
        await base.ShowDialog(owner);
        return _result == true;
    }

    private async void OnNext(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (_vm.Next())
            {
                _result = true;
                Close();
            }
        }
        catch (DeckException ex)
        {
            await Dialog.Error("Please check this", ex.Message);
        }
    }

    private void OnBack(object? sender, RoutedEventArgs e) => _vm.Back();

    private void OnCancel(object? sender, RoutedEventArgs e)
    {
        _result = false;
        Close();
    }

    private void OnRowClicked(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { DataContext: ItemRowVM row }) _vm.Preview = row;
    }
}
