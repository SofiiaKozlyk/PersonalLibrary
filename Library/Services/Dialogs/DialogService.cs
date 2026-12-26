using System.Windows;

namespace Library.Services.Dialogs;

public class DialogService : IDialogService
{
    public void ShowError(string message)
    {
        MessageBox.Show(message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public void ShowInformation(string message)
    {
        MessageBox.Show(message, "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
