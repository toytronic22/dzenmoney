using Avalonia.Controls;
using Avalonia.Interactivity;
using DzenMoney.App.ViewModels;

namespace DzenMoney.App.Views;

public partial class ChatView : UserControl
{
    public ChatView() => InitializeComponent();

    private void OnSuggestionClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string question } && DataContext is ChatViewModel vm)
            vm.AskSuggestionCommand.Execute(question);
    }
}
