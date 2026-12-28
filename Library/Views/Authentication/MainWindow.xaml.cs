using ClassLibrary.Entities;
using Library.Services.Navigation;
using Library.ViewModels.Authentication;
using Library.Views.Users;
using System.Windows;

namespace Library.Views.Authentication;

public partial class MainWindow : Window
{
    private readonly IWindowNavigationService _navigationService;

    public MainWindow(RegistrationViewModel viewModel, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        DataContext = viewModel;
        _navigationService = navigationService;
        viewModel.RegistrationSucceeded += OnRegistrationSucceeded;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegistrationViewModel viewModel)
        {
            viewModel.Password = PasswordBox.Password;
        }
    }

    private void OnRegistrationSucceeded(User user)
    {
        _navigationService.NavigateTo<UserWindow>(this, user);
    }

    private void HasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<LoginWindow>(this);
    }
}
