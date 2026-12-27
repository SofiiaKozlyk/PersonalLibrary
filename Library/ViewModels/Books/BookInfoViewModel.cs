using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace Library.ViewModels.Books;

public partial class BookInfoViewModel : ObservableObject
{
    private readonly IUserBookRepository _userBookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IPublisherRepository _publisherRepository;

    private User? _user;
    private Book? _book;
    private bool _isBookAdded;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string author = string.Empty;

    [ObservableProperty]
    private string publisher = string.Empty;

    [ObservableProperty]
    private string genre = string.Empty;

    [ObservableProperty]
    private string publicationYear = string.Empty;

    [ObservableProperty]
    private string language = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private BitmapImage? bookImage;

    [ObservableProperty]
    private string? selectedStatus;

    [ObservableProperty]
    private bool canAddBook;

    public ObservableCollection<string> Statuses { get; } = new()
    {
        "Заплановане",
        "Читаю",
        "Прочитане",
        "Улюблене",
        "Покинуте"
    };

    public BookInfoViewModel(IAuthorRepository authorRepository, IGenreRepository genreRepository, 
        IPublisherRepository publisherRepository, IUserBookRepository userBookRepository)
    {
        _userBookRepository = userBookRepository;
        _authorRepository = authorRepository;
        _genreRepository = genreRepository;
        _publisherRepository = publisherRepository;

        SelectedStatus = Statuses[0];
    }

    public void LoadBookInfo(Book book, User user)
    {
        _book = book;
        _user = user;

        Name = book.Name;
        Description = book.Description;
        PublicationYear = book.PublicationYear.ToString();
        Language = book.Language;

        var bookAuthor = _authorRepository.GetById(book.id_author);
        var bookGenre = _genreRepository.GetById(book.id_genre);
        var bookPublisher = _publisherRepository.GetById(book.id_publisher);

        Author = bookAuthor == null ? "Невідомий автор" : $"{bookAuthor.FirstName.Trim()} {bookAuthor.LastName.Trim()}";
        Genre = bookGenre?.Name ?? "Невідомий жанр";
        Publisher = bookPublisher?.Name ?? "Невідоме видавництво";

        LoadBookImage(book.Image);

        var currentStatus = _userBookRepository.GetBookStatus(user.id_user, book.id_book);
        SelectedStatus = currentStatus ?? Statuses[0];
        _isBookAdded = currentStatus != null;
        CanAddBook = !_isBookAdded;
    }

    private void LoadBookImage(string imagePath)
    {
        string baseDirectory = AppContext.BaseDirectory;
        string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", imagePath));
        BookImage = new BitmapImage(new Uri(fullPath));
    }

    [RelayCommand]
    private void AddBook()
    {
        if (_user == null || _book == null || SelectedStatus == null)
            return;

        if (_isBookAdded)
            return;

        _userBookRepository.Add(_user.id_user, _book.id_book, SelectedStatus);
        _isBookAdded = true;
        CanAddBook = false;
    }

    partial void OnSelectedStatusChanged(string? value)
    {
        if (!_isBookAdded || _user == null || _book == null || value == null)
            return;

        _userBookRepository.UpdateStatus(_user.id_user, _book.id_book, value);
    }
}
