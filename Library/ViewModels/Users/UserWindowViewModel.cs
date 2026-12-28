using ClassLibrary.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using Library.Models.Enums;
using Library.ViewModels.Shared;

namespace Library.ViewModels.Users;

public partial class UserWindowViewModel : ObservableObject
{
    public WindowNavigationViewModel Navigation { get; }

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

    public UserWindowViewModel()
    {
        Navigation = new WindowNavigationViewModel(NavigationTarget.UserWindow);
    }

    public void LoadUser(User user)
    {
        Login = user.Login;
        FirstName = user.FirstName;
        LastName = user.LastName;
        Birthday = user.Birthday.ToString();
        RegistrationDate = user.RegistrationDate.ToString();

        CanOpenAdmin = user.Status.Trim() == "Admin";
    }
}
