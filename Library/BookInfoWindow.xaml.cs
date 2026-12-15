using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class BookInfoWindow : Window
{
    private Window Window;
    private User User;
    private Book Book;
    private readonly AuthorRepository _authorRepository = new();
    private readonly GenreRepository _genreRepository = new();
    private readonly PublisherRepository _publisherRepository = new();
    private readonly UserBookRepository _userBookRepository = new();

    public BookInfoWindow(Book book, Window window, User user)
    {
        InitializeComponent();
        Window = window;
        User = user;
        Book = book;
        string baseDirectory = AppContext.BaseDirectory;
        string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", Book.Image);
        fullPath = System.IO.Path.GetFullPath(fullPath);
        BookImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
        BookName.Text = Book.Name;

        var author = _authorRepository.GetById(Book.id_author);
        var genre = _genreRepository.GetById(Book.id_genre);
        var publisher = _publisherRepository.GetById(Book.id_publisher);
        if (author != null)
        {
            BookAuthor.Text = $"{author.FirstName.Trim()} {author.LastName.Trim()}";
        }

        if (genre != null)
        {
            BookGenre.Text = genre.Name;
        }

        if (publisher != null)
        {
            BookPublisher.Text = publisher.Name;
        }

        AddButton.IsEnabled = !_userBookRepository.IsBookAdded(User.id_user, Book.id_book);
        BookDescription.Text = Book.Description;
        BookPublicationYear.Text = $"{Book.PublicationYear}";
        BookLanguage.Text = Book.Language;
    }

    private void ReturnButton_Click(object sender, RoutedEventArgs e)
    {
        if (Window is UserWindow userWindow)
            ReturnToUserWindow(userWindow);
        else if (Window is BookCatalogWindow catalogWindow)
            ReturnToCatalogWindow(catalogWindow);
        else if (Window is BookSearchWindow searchWindow)
            ReturnToSearchWindow(searchWindow);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (BookStatusComboBox.SelectedItem is not ComboBoxItem selectedItem)
            return;

        var status = selectedItem.Content.ToString();
        if (status == null)
            return;

        _userBookRepository.Add(User.id_user, Book.id_book, status);
        AddButton.IsEnabled = false;
    }

    private void BookStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (User == null || Book == null)
            return;

        if (BookStatusComboBox.SelectedItem is not ComboBoxItem selectedItem)
            return;

        if (!_userBookRepository.IsBookAdded(User.id_user, Book.id_book))
            return;

        _userBookRepository.UpdateStatus(User.id_user, Book.id_book, selectedItem.Content.ToString());
    }

    private void ReturnToUserWindow(UserWindow userWindow)
    {
        var selectedItem = userWindow.BookStatusComboBox.SelectedItem as ComboBoxItem;
        if (selectedItem == null)
            return;

        var page = new BookCatalogPage(selectedItem.Content.ToString()!, null, null, "Усі", null, null, userWindow, User);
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
            catalogWindow, User);

        catalogWindow.BookCatalogFrame.Content = page;
        Hide();
        catalogWindow.Show();
    }

    private void ReturnToSearchWindow(BookSearchWindow searchWindow)
    {
        var searchText = searchWindow.SearchText.Text;
        var page = new BookCatalogPage(searchText, null, null, "Усі", null, null, searchWindow, User);
        searchWindow.BookCatalogFrame.Content = page;
        Hide();
        searchWindow.Show();
    }
}
