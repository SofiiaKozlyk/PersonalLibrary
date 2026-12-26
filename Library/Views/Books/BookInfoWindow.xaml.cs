using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Services;
using Library.Views.Users;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Library.Views.Books;

public partial class BookInfoWindow : Window
{
    private readonly Window _parentWindow;
    private readonly User _user;
    private readonly Book _book;
    private readonly IAuthorRepository _authorRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IPageNavigationService _pageNavigationService;

    public BookInfoWindow(Book book, Window window, User user, IAuthorRepository authorRepository, IGenreRepository genreRepository, 
        IPublisherRepository publisherRepository, IUserBookRepository userBookRepository, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _parentWindow = window;
        _user = user;
        _book = book;
        _authorRepository = authorRepository;
        _genreRepository = genreRepository;
        _publisherRepository = publisherRepository;
        _userBookRepository = userBookRepository;
        _pageNavigationService = pageNavigationService;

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

        _pageNavigationService.NavigateTo<BookCatalogPage>(userWindow.BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = selectedItem.Content.ToString(),
                Language = "Усі",
                Window = userWindow,
                User = _user
            });

        userWindow.Show();
        Close();
    }

    private void ReturnToCatalogWindow(BookCatalogWindow catalogWindow)
    {
        var selectedItem = catalogWindow.SortComboBox.SelectedItem as ComboBoxItem;
        if (selectedItem == null)
            return;

        _pageNavigationService.NavigateTo<BookCatalogPage>(catalogWindow.BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = selectedItem.Content.ToString(),
                GenreId = catalogWindow.GetSelectedId(catalogWindow.genresComboBox),
                Year = catalogWindow.GetSelectedYear(),
                Language = catalogWindow.GetSelectedLanguage(),
                AuthorId = catalogWindow.GetSelectedId(catalogWindow.authorsComboBox),
                PublisherId = catalogWindow.GetSelectedId(catalogWindow.publishersComboBox),
                Window = catalogWindow,
                User = _user
            });

        catalogWindow.Show();
        Close();
    }

    private void ReturnToSearchWindow(BookSearchWindow searchWindow)
    {
        var searchText = searchWindow.SearchText.Text;
        _pageNavigationService.NavigateTo<BookCatalogPage>(searchWindow.BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = searchText,
                Language = "Усі",
                Window = searchWindow,
                User = _user
            });

        searchWindow.Show();
        Close();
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
