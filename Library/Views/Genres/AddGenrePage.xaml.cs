using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Genres;

public partial class AddGenrePage : Page
{
    private readonly IGenreRepository _genreRepository;

    public AddGenrePage(IGenreRepository genreRepository)
    {
        InitializeComponent();
        _genreRepository = genreRepository;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        string name = NameText.Text.Trim();
        string description = DescriptionText.Text.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description))
        {
            MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (_genreRepository.Exists(name))
        {
            MessageBox.Show("Такий жанр вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var genre = new Genre
        {
            Name = name,
            Description = description
        };

        _genreRepository.Add(genre);
        MessageBox.Show("Жанр успішно додано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
