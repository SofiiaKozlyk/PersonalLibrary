using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Publishers;

public partial class AddPublisherPage : Page
{
    private readonly IPublisherRepository _publisherRepository;

    public AddPublisherPage(IPublisherRepository publisherRepository)
    {
        InitializeComponent();
        _publisherRepository = publisherRepository;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        string name = NameText.Text.Trim();
        string email = EmailText.Text.Trim();
        string country = CountryText.Text.Trim();

        string? validationError = PublisherValidator.Validate(name, email, country);
        if (validationError != null)
        {
            MessageBox.Show(validationError, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (_publisherRepository.ExistsByNameOrEmail(name, email))
        {
            MessageBox.Show("Таке видавництво вже існує!", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var publisher = new Publisher
        {
            Name = name,
            Email = email,
            Country = country
        };

        _publisherRepository.Add(publisher);
        MessageBox.Show("Видавництво успішно додано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
