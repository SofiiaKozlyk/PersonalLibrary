using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models;
using Library.Services.Dialogs;
using System.Collections.ObjectModel;
using System.Linq;

namespace Library.ViewModels.Books;

public partial class AddBookViewModel : ObservableObject
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly IDialogService _dialogService;

    public ObservableCollection<LookupItem> Genres { get; } = new();
    public ObservableCollection<LookupItem> Authors { get; } = new();
    public ObservableCollection<LookupItem> Publishers { get; } = new();

    public AddBookViewModel(IBookRepository bookRepository, IGenreRepository genreRepository, IAuthorRepository authorRepository,
        IPublisherRepository publisherRepository, IDialogService dialogService)
    {
        _bookRepository = bookRepository;
        _genreRepository = genreRepository;
        _authorRepository = authorRepository;
        _publisherRepository = publisherRepository;
        _dialogService = dialogService;

        LoadComboBoxItems();
    }

    [ObservableProperty]
    private string image = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string language = string.Empty;

    [ObservableProperty]
    private string publicationYear = string.Empty;

    [ObservableProperty]
    private int? selectedGenreId;

    [ObservableProperty]
    private int? selectedAuthorId;

    [ObservableProperty]
    private int? selectedPublisherId;

    private void LoadComboBoxItems()
    {
        foreach (var genre in _genreRepository.GetAllGenres())
        {
            Genres.Add(new LookupItem
            {
                Id = genre.id_genre,
                DisplayName = genre.Name.Trim()
            });
        }

        foreach (var author in _authorRepository.GetAllAuthors())
        {
            Authors.Add(new LookupItem
            {
                Id = author.id_author,
                DisplayName = $"{author.LastName.Trim()} {author.FirstName.Trim()}"
            });
        }

        foreach (var publisher in _publisherRepository.GetAllPublishers())
        {
            Publishers.Add(new LookupItem
            {
                Id = publisher.id_publisher,
                DisplayName = publisher.Name.Trim()
            });
        }

        SelectedGenreId = Genres.FirstOrDefault()?.Id;
        SelectedAuthorId = Authors.FirstOrDefault()?.Id;
        SelectedPublisherId = Publishers.FirstOrDefault()?.Id;
    }

    [RelayCommand]
    private void AddBook()
    {
        string normalizedImage = Image.Trim();
        string normalizedName = Name.Trim();
        string normalizedDescription = Description.Trim();
        string normalizedLanguage = Language.Trim();
        string normalizedPublicationYear = PublicationYear.Trim();

        string? validationError = BookValidator.Validate(normalizedImage, normalizedName, 
            normalizedDescription, normalizedLanguage, normalizedPublicationYear);
        if (validationError != null)
        {
            _dialogService.ShowError(validationError);
            return;
        }

        if (!int.TryParse(normalizedPublicationYear, out int year))
            return;

        if (_bookRepository.ExistsByName(normalizedName))
        {
            _dialogService.ShowError("Така книга вже існує!");
            return;
        }

        if (SelectedGenreId == null ||
            SelectedAuthorId == null ||
            SelectedPublisherId == null)
        {
            _dialogService.ShowError("Виберіть жанр, автора та видавництво!");
            return;
        }

        var book = new Book
        {
            Image = normalizedImage,
            Name = normalizedName,
            Description = normalizedDescription,
            Language = normalizedLanguage,
            PublicationYear = year,
            id_genre = SelectedGenreId.Value,
            id_author = SelectedAuthorId.Value,
            id_publisher = SelectedPublisherId.Value
        };

        _bookRepository.Add(book);
        _dialogService.ShowInformation("Книгу успішно додано!");
    }
}
