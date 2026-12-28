using ClassLibrary.Entities;
using Library.Services.Navigation;
using Library.ViewModels.Authentication;
using Library.Views.Users;
using System.Windows;

namespace Library.Views.Authentication;

public partial class LoginWindow : Window
{
    private readonly IWindowNavigationService _navigationService;

    public LoginWindow(LoginViewModel viewModel, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        DataContext = viewModel;
        _navigationService = navigationService;
        viewModel.LoginSucceeded += OnLoginSucceeded;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel)
        {
            viewModel.Password = PasswordBox.Password;
        }
    }

    private void OnLoginSucceeded(User user)
    {
        _navigationService.NavigateTo<UserWindow>(this, user);
    }

    private void NotHasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<MainWindow>(this);
    }
}
