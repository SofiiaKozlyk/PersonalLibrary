using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models;
using Library.Models.Enums;
using System.Collections.ObjectModel;

namespace Library.ViewModels.Books;

public partial class BookCatalogWindowViewModel : ObservableObject
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IPublisherRepository _publisherRepository;

    public ObservableCollection<SelectionItem<NavigationTarget>> Windows { get; } = new()
    {
        new() { Name = "Моя сторінка", Value = NavigationTarget.UserWindow },
        new() { Name = "Каталог книг", Value = NavigationTarget.BookCatalogWindow },
        new() { Name = "Пошук", Value = NavigationTarget.BookSearchWindow },
        new() { Name = "Сторінка адміністратора", Value = NavigationTarget.AdminWindow },
        new() { Name = "Вийти", Value = NavigationTarget.MainWindow }
    };

    public ObservableCollection<SelectionItem<string>> SortOptions { get; } = new()
    {
        new() { Name = "Від А до Я", Value = "Від А до Я" },
        new() { Name = "Від Я до А", Value = "Від Я до А" }
    };

    public ObservableCollection<SelectionItem<int?>> Genres { get; } = new();
    public ObservableCollection<SelectionItem<int?>> PublicationYears { get; } = new();
    public ObservableCollection<SelectionItem<string>> Languages { get; } = new();
    public ObservableCollection<SelectionItem<int?>> Authors { get; } = new();
    public ObservableCollection<SelectionItem<int?>> Publishers { get; } = new();

    [ObservableProperty]
    private SelectionItem<NavigationTarget>? selectedWindow;

    [ObservableProperty]
    private SelectionItem<string> selectedSort;

    [ObservableProperty]
    private SelectionItem<int?> selectedGenre;

    [ObservableProperty]
    private SelectionItem<int?> selectedYear;

    [ObservableProperty]
    private SelectionItem<string> selectedLanguage;

    [ObservableProperty]
    private SelectionItem<int?> selectedAuthor;

    [ObservableProperty]
    private SelectionItem<int?> selectedPublisher;

    [ObservableProperty]
    private bool isFilterVisible;

    [ObservableProperty]
    private bool canOpenAdmin;

    public BookCatalogWindowViewModel(IBookRepository bookRepository, IGenreRepository genreRepository,
        IAuthorRepository authorRepository, IPublisherRepository publisherRepository)
    {
        _bookRepository = bookRepository;
        _genreRepository = genreRepository;
        _authorRepository = authorRepository;
        _publisherRepository = publisherRepository;

        LoadFilters();
        SelectedWindow = Windows[1];
    }

    private void LoadFilters()
    {
        Genres.Add(new() { Name = "Усі", Value = null });
        foreach (var genre in _genreRepository.GetAllGenres())
        {
            Genres.Add(new()
            {
                Name = genre.Name.Trim(),
                Value = genre.id_genre
            });
        }

        PublicationYears.Add(new() { Name = "Усі", Value = null });
        foreach (var year in _bookRepository.GetAvailablePublicationYears())
        {
            PublicationYears.Add(new()
            {
                Name = year.ToString(),
                Value = year
            });
        }

        Languages.Add(new() { Name = "Усі", Value = null });
        foreach (var language in _bookRepository.GetAvailableLanguages())
        {
            Languages.Add(new()
            {
                Name = language,
                Value = language
            });
        }

        Authors.Add(new() { Name = "Усі", Value = null });
        foreach (var author in _authorRepository.GetAllAuthors())
        {
            Authors.Add(new()
            {
                Name = $"{author.LastName.Trim()} {author.FirstName.Trim()}",
                Value = author.id_author
            });
        }

        Publishers.Add(new() { Name = "Усі", Value = null });
        foreach (var publisher in _publisherRepository.GetAllPublishers())
        {
            Publishers.Add(new()
            {
                Name = publisher.Name.Trim(),
                Value = publisher.id_publisher
            });
        }

        SelectedSort = SortOptions[0];
        SelectedGenre = Genres[0];
        SelectedYear = PublicationYears[0];
        SelectedLanguage = Languages[0];
        SelectedAuthor = Authors[0];
        SelectedPublisher = Publishers[0];
    }

    public void LoadUser(User user)
    {
        CanOpenAdmin = user.Status.Trim() == "Admin";
    }

    [RelayCommand]
    private void ToggleFilters()
    {
        IsFilterVisible = !IsFilterVisible;
    }
}
