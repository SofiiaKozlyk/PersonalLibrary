using ClassLibrary.Entities;
using ClassLibrary.Helpers;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Services.Dialogs;
using System;

namespace Library.ViewModels.Authentication;

public partial class RegistrationViewModel : ObservableObject
{
    private readonly IUserRepository _userRepository;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string birthday = string.Empty;

    public event Action<User>? RegistrationSucceeded;

    public RegistrationViewModel(IUserRepository userRepository, IDialogService dialogService)
    {
        _userRepository = userRepository;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private void Register()
    {
        string normalizedFirstName = FirstName.Trim();
        string normalizedLastName = LastName.Trim();
        string normalizedLogin = Login.Trim();
        string normalizedEmail = Email.Trim();
        string normalizedBirthday = Birthday.Trim();

        string? validationError = RegistrationValidator.Validate(normalizedFirstName, normalizedLastName, normalizedLogin, 
            Password, normalizedEmail, normalizedBirthday);
        if (validationError != null)
        {
            _dialogService.ShowError(validationError);
            return;
        }

        if (_userRepository.ExistsByLoginOrEmail(normalizedLogin, normalizedEmail))
        {
            _dialogService.ShowError("Користувач з таким логіном або email вже існує!");
            return;
        }

        DateTime birthdayDate = DateTime.ParseExact(normalizedBirthday, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
        string passwordHash = PasswordHasher.Hash(Password);
        var user = new User
        {
            Login = normalizedLogin,
            Password = passwordHash,
            FirstName = normalizedFirstName,
            LastName = normalizedLastName,
            Email = normalizedEmail,
            Birthday = birthdayDate,
            RegistrationDate = DateTime.Today,
            Status = "User"
        };

        try
        {
            _userRepository.Add(user);
            _dialogService.ShowInformation("Користувача успішно зареєстровано!");

            var registeredUser = _userRepository.GetByLogin(normalizedLogin);
            if (registeredUser != null)
            {
                RegistrationSucceeded?.Invoke(registeredUser);
            }
        }
        catch (Exception)
        {
            _dialogService.ShowError("Не вдалося зареєструвати користувача. Спробуйте ще раз.");
        }
    }
}
