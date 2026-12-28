using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Services.Dialogs;
using Library.Services.Security;
using System;

namespace Library.ViewModels.Authentication;

public partial class LoginViewModel : ObservableObject
{
    private readonly IUserRepository _userRepository;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    public event Action<User>? LoginSucceeded;

    public LoginViewModel(IUserRepository userRepository, IDialogService dialogService)
    {
        _userRepository = userRepository;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private void LoginUser()
    {
        string normalizedLogin = Login.Trim();
        if (string.IsNullOrWhiteSpace(normalizedLogin) || string.IsNullOrWhiteSpace(Password))
        {
            _dialogService.ShowError("Введіть логін і пароль!");
            return;
        }

        var user = _userRepository.GetByLogin(normalizedLogin);
        if (user == null || !PasswordHasher.Verify(Password, user.Password))
        {
            _dialogService.ShowError("Неправильний логін або пароль!");
            return;
        }

        // Gradual migration of an old password to BCrypt
        if (!PasswordHasher.IsHashed(user.Password))
        {
            user.Password = PasswordHasher.Hash(Password);
            _userRepository.Update(user);
        }

        LoginSucceeded?.Invoke(user);
    }
}
