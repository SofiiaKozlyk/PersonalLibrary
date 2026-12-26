using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Globalization;

namespace Library.ViewModels.Authors;

public partial class AddAuthorViewModel : ObservableObject
{
    private readonly IAuthorRepository _authorRepository;

    public AddAuthorViewModel(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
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
            ShowMessage(validationError, true);
            return;
        }

        if (_authorRepository.Exists(normalizedFirstName, normalizedLastName))
        {
            ShowMessage("Такий автор вже існує!", true);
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
        ShowMessage("Автора успішно додано!", false);
    }

    private void ShowMessage(string message, bool isError)
    {
        Message = message;
        IsError = isError;
    }
}
