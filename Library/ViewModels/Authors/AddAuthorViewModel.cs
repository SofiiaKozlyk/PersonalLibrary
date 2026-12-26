using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Services.Dialogs;
using System;
using System.Globalization;

namespace Library.ViewModels.Authors;

public partial class AddAuthorViewModel : ObservableObject
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IDialogService _dialogService;

    public AddAuthorViewModel(IAuthorRepository authorRepository, IDialogService dialogService)
    {
        _authorRepository = authorRepository;
        _dialogService = dialogService;
    }

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string birthday = string.Empty;

    [ObservableProperty]
    private string country = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    [ObservableProperty]
    private bool isError;

    [RelayCommand]
    private void AddAuthor()
    {
        string normalizedFirstName = FirstName.Trim();
        string normalizedLastName = LastName.Trim();
        string normalizedBirthday = Birthday.Trim();
        string normalizedCountry = Country.Trim();

        string? validationError = AuthorValidator.Validate(normalizedFirstName, normalizedLastName, normalizedBirthday, normalizedCountry);
        if (validationError != null)
        {
            _dialogService.ShowError(validationError);
            return;
        }

        if (_authorRepository.Exists(normalizedFirstName, normalizedLastName))
        {
            _dialogService.ShowError("Такий автор вже існує!");
            return;
        }

        DateTime birthDate = DateTime.ParseExact(normalizedBirthday, "dd.MM.yyyy", CultureInfo.InvariantCulture);
        var author = new Author
        {
            FirstName = normalizedFirstName,
            LastName = normalizedLastName,
            Birthday = birthDate,
            Country = normalizedCountry
        };

        _authorRepository.Add(author);
        _dialogService.ShowInformation("Автора успішно додано!");
    }
}
