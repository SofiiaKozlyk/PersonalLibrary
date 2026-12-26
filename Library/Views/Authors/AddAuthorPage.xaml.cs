using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Authors;

public partial class AddAuthorPage : Page
{
    private readonly IAuthorRepository _authorRepository;

    public AddAuthorPage(IAuthorRepository authorRepository)
    {
        InitializeComponent();
        _authorRepository = authorRepository;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        string firstName = FirstNameText.Text.Trim();
        string lastName = LastNameText.Text.Trim();
        string birthdayText = BirthdayText.Text.Trim();
        string country = CountryText.Text.Trim();

        string? validationError = AuthorValidator.Validate(firstName, lastName, birthdayText, country);
        if (validationError != null)
        {
            MessageBox.Show(validationError, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (_authorRepository.Exists(firstName, lastName))
        {
            MessageBox.Show("Такий автор вже існує!", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DateTime birthday = DateTime.ParseExact(birthdayText, "dd.MM.yyyy", CultureInfo.InvariantCulture);
        var author = new Author
        {
            FirstName = firstName,
            LastName = lastName,
            Birthday = birthday,
            Country = country
        };

        _authorRepository.Add(author);
        MessageBox.Show("Автора успішно додано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
