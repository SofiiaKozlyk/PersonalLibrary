using ClassLibrary.Helpers;
using ClassLibrary.Interfaces;
using Library.Services;
using Library.Views.Users;
using System.Windows;

namespace Library.Views.Authentication;

public partial class LoginWindow : Window
{
    private readonly IUserRepository _userRepository;
    private readonly IWindowNavigationService _navigationService;

    public LoginWindow(IUserRepository userRepository, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _userRepository = userRepository;
        _navigationService = navigationService;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginText.Text.Trim();
        string password = PasswordBox.Password;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введіть логін і пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var user = _userRepository.GetByLogin(login);
        if (user == null || !PasswordHasher.Verify(password, user.Password))
        {
            MessageBox.Show("Неправильний логін або пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Gradual migration of an old password to BCrypt
        if (!PasswordHasher.IsHashed(user.Password))
        {
            user.Password = PasswordHasher.Hash(password);
            _userRepository.Update(user);
        }

        _navigationService.NavigateTo<UserWindow>(this, user);
    }

    private void NotHasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<MainWindow>(this);
    }
}
