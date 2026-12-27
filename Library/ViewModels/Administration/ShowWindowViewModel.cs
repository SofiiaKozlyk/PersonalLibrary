using CommunityToolkit.Mvvm.ComponentModel;
using Library.Models;
using Library.Models.Enums;
using Library.ViewModels.Shared;
using System.Collections.ObjectModel;

namespace Library.ViewModels.Administration;

public partial class ShowWindowViewModel : ObservableObject
{
    public ObservableCollection<SelectionItem<AdminTable>> Tables { get; } = new()
    {
        new() { Name = "Автори", Value = AdminTable.Author },
        new() { Name = "Видавництва", Value = AdminTable.Publisher },
        new() { Name = "Жанри", Value = AdminTable.Genre },
        new() { Name = "Користувачі", Value = AdminTable.User },
        new() { Name = "Книги", Value = AdminTable.Book },
        new() { Name = "Додані книги", Value = AdminTable.AddBook }
    };

    public ObservableCollection<SelectionItem<AdminAction>> Actions { get; } = new()
    {
        new() { Name = "Переглянути", Value = AdminAction.View },
        new() { Name = "Змінити", Value = AdminAction.Edit },
        new() { Name = "Видалити", Value = AdminAction.Delete },
        new() { Name = "Додати", Value = AdminAction.Add },
        new() { Name = "Статистика", Value = AdminAction.Statistics }
    };

    [ObservableProperty]
    private SelectionItem<AdminTable> selectedTable;

    [ObservableProperty]
    private SelectionItem<AdminAction> selectedAction;

    public WindowNavigationViewModel Navigation { get; }

    public ShowWindowViewModel()
    {
        SelectedTable = Tables[0];
        SelectedAction = Actions[0];
        Navigation = new WindowNavigationViewModel(NavigationTarget.AdminWindow);
    }
}
