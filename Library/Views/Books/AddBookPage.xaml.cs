using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Books;

public partial class AddBookPage : Page
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IPublisherRepository _publisherRepository;

    public AddBookPage(IBookRepository bookRepository, IGenreRepository genreRepository, 
        IAuthorRepository authorRepository, IPublisherRepository publisherRepository)
    {
        InitializeComponent();

        _bookRepository = bookRepository;
        _genreRepository = genreRepository;
        _authorRepository = authorRepository;
        _publisherRepository = publisherRepository;

        AddComboBoxItems();
    }

    private void AddComboBoxItems()
    {
        foreach (var genre in _genreRepository.GetAllGenres())
        {
            GenreComboBox.Items.Add(new ComboBoxItem
            {
                Content = genre.Name.Trim(),
                Tag = genre.id_genre
            });
        }

        foreach (var author in _authorRepository.GetAllAuthors())
        {
            AuthorComboBox.Items.Add(new ComboBoxItem
            {
                Content = $"{author.LastName.Trim()} {author.FirstName.Trim()}",
                Tag = author.id_author
            });
        }

        foreach (var publisher in _publisherRepository.GetAllPublishers())
        {
            PublisherComboBox.Items.Add(new ComboBoxItem
            {
                Content = publisher.Name.Trim(),
                Tag = publisher.id_publisher
            });
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        string image = ImageText.Text.Trim();
        string name = NameText.Text.Trim();
        string description = DescriptionText.Text.Trim();
        string language = LanguageText.Text.Trim();
        string publicationYearText = PublicationYearText.Text.Trim();

        string? validationError = BookValidator.Validate(image, name, description, language, publicationYearText);
        if (validationError != null)
        {
            MessageBox.Show(validationError, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!int.TryParse(PublicationYearText.Text, out int publicationYear))
            return;

        if (_bookRepository.ExistsByName(name))
        {
            MessageBox.Show("Така книга вже існує!", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (GenreComboBox.SelectedItem is not ComboBoxItem genreItem ||
            AuthorComboBox.SelectedItem is not ComboBoxItem authorItem ||
            PublisherComboBox.SelectedItem is not ComboBoxItem publisherItem)
        {
            MessageBox.Show("Виберіть жанр, автора та видавництво!", "Помилка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var book = new Book
        {
            Image = image,
            Name = name,
            Description = description,
            Language = language,
            PublicationYear = publicationYear,
            id_genre = (int)genreItem.Tag,
            id_publisher = (int)publisherItem.Tag,
            id_author = (int)authorItem.Tag
        };

        _bookRepository.Add(book);
        MessageBox.Show("Книгу успішно додано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
