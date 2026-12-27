using ClassLibrary.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using Library.Models;
using Library.Models.Enums;
using System.Collections.ObjectModel;

namespace Library.ViewModels.Users;

public partial class UserWindowViewModel : ObservableObject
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

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string birthday = string.Empty;

    [ObservableProperty]
    private string registrationDate = string.Empty;

    [ObservableProperty]
    private bool canOpenAdmin;

    public void LoadUser(User user)
    {
        Login = user.Login;
        FirstName = user.FirstName;
        LastName = user.LastName;
        Birthday = user.Birthday.ToString();
        RegistrationDate = user.RegistrationDate.ToString();

        CanOpenAdmin = user.Status.Trim() == "Admin";
        SelectedWindow = Windows[0];
    }
}
