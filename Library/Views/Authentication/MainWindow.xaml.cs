using ClassLibrary.Entities;
using ClassLibrary.Helpers;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using Library.Services;
using Library.Views.Users;
using System;
using System.Windows;

namespace Library.Views.Authentication;

public partial class MainWindow : Window
{
    private readonly IUserRepository _userRepository;
    private readonly IWindowNavigationService _navigationService;

    public MainWindow(IUserRepository userRepository, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _userRepository = userRepository;
        _navigationService = navigationService;
    }

    private void RegistrationButton_Click(object sender, RoutedEventArgs e)
    {
        string firstName = FirstNameText.Text.Trim();
        string lastName = LastNameText.Text.Trim();
        string login = LoginText.Text.Trim();
        string password = PasswordBox.Password;
        string email = EmailText.Text.Trim();
        string birthdayText = BirthdayText.Text.Trim();

        string? validationError = RegistrationValidator.Validate(firstName, lastName, login, password, email, birthdayText);
        if (validationError != null)
        {
            MessageBox.Show(validationError, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (_userRepository.ExistsByLoginOrEmail(login, email))
        {
            MessageBox.Show("Користувач з таким логіном або email вже існує!", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DateTime birthday = DateTime.ParseExact(birthdayText, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
        string passwordHash = PasswordHasher.Hash(password);
        var user = new User
        {
            Login = login,
            Password = passwordHash,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Birthday = birthday,
            RegistrationDate = DateTime.Today,
            Status = "User"
        };

        try
        {
            _userRepository.Add(user);
            MessageBox.Show( "Користувача успішно зареєстровано!", "Успішно",
                MessageBoxButton.OK, MessageBoxImage.Information);

            var registeredUser = _userRepository.GetByLogin(login);
            if (registeredUser != null && PasswordHasher.Verify(password, user.Password))
            {
                _navigationService.NavigateTo<UserWindow>(this, registeredUser);
            }
        }
        catch (Exception)
        {
            MessageBox.Show("Не вдалося зареєструвати користувача. Спробуйте ще раз.", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void HasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<LoginWindow>(this);
    }
}
