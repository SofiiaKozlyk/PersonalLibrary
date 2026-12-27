using CommunityToolkit.Mvvm.ComponentModel;
using Library.Models;
using Library.Models.Enums;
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

    public ObservableCollection<SelectionItem<NavigationTarget>> Windows { get; } = new()
    {
        new() { Name = "Моя сторінка", Value = NavigationTarget.UserWindow },
        new() { Name = "Каталог книг", Value = NavigationTarget.BookCatalogWindow },
        new() { Name = "Пошук", Value = NavigationTarget.BookSearchWindow },
        new() { Name = "Сторінка адміністратора", Value = NavigationTarget.AdminWindow },
        new() { Name = "Вийти", Value = NavigationTarget.MainWindow }
    };

    [ObservableProperty]
    private SelectionItem<AdminTable> selectedTable;

    [ObservableProperty]
    private SelectionItem<AdminAction> selectedAction;

    [ObservableProperty]
    private SelectionItem<NavigationTarget> selectedWindow;

    public ShowWindowViewModel()
    {
        SelectedTable = Tables[0];
        SelectedAction = Actions[0];
        SelectedWindow = Windows[3];
    }
}
