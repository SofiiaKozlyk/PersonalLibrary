using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Library;

public partial class BookInfoWindow : Window
{
    private readonly Window _parentWindow;
    private readonly User _user;
    private readonly Book _book;
    private readonly AuthorRepository _authorRepository = new();
    private readonly GenreRepository _genreRepository = new();
    private readonly PublisherRepository _publisherRepository = new();
    private readonly UserBookRepository _userBookRepository = new();

    public BookInfoWindow(Book book, Window window, User user)
    {
        InitializeComponent();
        _parentWindow = window;
        _user = user;
        _book = book;

        LoadBookInfo();
    }

    private void ReturnButton_Click(object sender, RoutedEventArgs e)
    {
        if (_parentWindow is UserWindow userWindow)
            ReturnToUserWindow(userWindow);
        else if (_parentWindow is BookCatalogWindow catalogWindow)
            ReturnToCatalogWindow(catalogWindow);
        else if (_parentWindow is BookSearchWindow searchWindow)
            ReturnToSearchWindow(searchWindow);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (BookStatusComboBox.SelectedItem is not ComboBoxItem selectedItem)
            return;

        var status = selectedItem.Content.ToString();
        if (status == null)
            return;

        _userBookRepository.Add(_user.id_user, _book.id_book, status);
        AddButton.IsEnabled = false;
    }

    private void BookStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_user == null || _book == null)
            return;

        if (BookStatusComboBox.SelectedItem is not ComboBoxItem selectedItem)
            return;

        if (!_userBookRepository.IsBookAdded(_user.id_user, _book.id_book))
            return;

        _userBookRepository.UpdateStatus(_user.id_user, _book.id_book, selectedItem.Content.ToString());
    }

    private void ReturnToUserWindow(UserWindow userWindow)
    {
        var selectedItem = userWindow.BookStatusComboBox.SelectedItem as ComboBoxItem;
        if (selectedItem == null)
            return;

        var page = new BookCatalogPage(selectedItem.Content.ToString()!, null, null, "Усі", null, null, userWindow, _user);
        userWindow.BookCatalogFrame.Content = page;
        Hide();
        userWindow.Show();
    }

    private void ReturnToCatalogWindow(BookCatalogWindow catalogWindow)
    {
        var selectedItem = catalogWindow.SortComboBox.SelectedItem as ComboBoxItem;
        if (selectedItem == null)
            return;

        var page = new BookCatalogPage(
            selectedItem.Content.ToString(),
            catalogWindow.GetSelectedId(catalogWindow.genresComboBox),
            catalogWindow.GetSelectedYear(),
            catalogWindow.GetSelectedLanguage(),
            catalogWindow.GetSelectedId(catalogWindow.authorsComboBox),
            catalogWindow.GetSelectedId(catalogWindow.publishersComboBox),
            catalogWindow, _user);

        catalogWindow.BookCatalogFrame.Content = page;
        Hide();
        catalogWindow.Show();
    }

    private void ReturnToSearchWindow(BookSearchWindow searchWindow)
    {
        var searchText = searchWindow.SearchText.Text;
        var page = new BookCatalogPage(searchText, null, null, "Усі", null, null, searchWindow, _user);
        searchWindow.BookCatalogFrame.Content = page;
        Hide();
        searchWindow.Show();
    }

    private void LoadBookInfo()
    {
        LoadBookImage();

        BookName.Text = _book.Name;
        BookDescription.Text = _book.Description;
        BookPublicationYear.Text = _book.PublicationYear.ToString();
        BookLanguage.Text = _book.Language;

        LoadBookDetails();
        AddButton.IsEnabled = !_userBookRepository.IsBookAdded(_user.id_user, _book.id_book);
    }

    private void LoadBookImage()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", _book.Image));
        BookImage.Source = new BitmapImage(new Uri(fullPath));
    }

    private void LoadBookDetails()
    {
        var author = _authorRepository.GetById(_book.id_author);
        var genre = _genreRepository.GetById(_book.id_genre);
        var publisher = _publisherRepository.GetById(_book.id_publisher);

        BookAuthor.Text = author == null ? "Невідомий автор" : $"{author.FirstName.Trim()} {author.LastName.Trim()}";
        BookGenre.Text = genre?.Name ?? "Невідомий жанр";
        BookPublisher.Text = publisher?.Name ?? "Невідоме видавництво";
    }
}
