using CommunityToolkit.Mvvm.ComponentModel;
using Library.Models;
using Library.Models.Enums;
using System.Collections.ObjectModel;
using System.Linq;

namespace Library.ViewModels.Shared;

public partial class WindowNavigationViewModel : ObservableObject
{
    public ObservableCollection<SelectionItem<NavigationTarget>> Windows { get; } = new()
    {
        new() { Name = "Моя сторінка", Value = NavigationTarget.UserWindow },
        new() { Name = "Каталог книг", Value = NavigationTarget.BookCatalogWindow },
        new() { Name = "Пошук", Value = NavigationTarget.BookSearchWindow },
        new() { Name = "Сторінка адміністратора", Value = NavigationTarget.AdminWindow },
        new() { Name = "Вийти", Value = NavigationTarget.MainWindow }
    };

    [ObservableProperty]
    private SelectionItem<NavigationTarget>? selectedWindow;

    public WindowNavigationViewModel(NavigationTarget initialTarget)
    {
        SelectedWindow = Windows.FirstOrDefault(w => w.Value == initialTarget);
    }
}
