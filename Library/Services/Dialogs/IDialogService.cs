namespace Library.Services.Dialogs;

public interface IDialogService
{
    void ShowError(string message);
    void ShowInformation(string message);
    bool ShowConfirmation(string message, string title);
}
