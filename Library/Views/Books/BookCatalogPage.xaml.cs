using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Services;
using Library.Views.Users;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Library.Views.Books;

public partial class BookCatalogPage : Page
{
    private readonly string _sort;
    private readonly int? _genreId;
    private readonly int? _year;
    private readonly string _language;
    private readonly int? _authorId;
    private readonly int? _publisherId;
    private readonly User _user;
    private readonly IBookRepository _bookRepository;
    private readonly IWindowNavigationService _navigationService;

    public BookCatalogPage(BookCatalogPageParameters parameters, IBookRepository bookRepository, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _sort = parameters.SortItem;
        _genreId = parameters.GenreId;
        _year = parameters.Year;
        _language = parameters.Language;
        _authorId = parameters.AuthorId;
        _publisherId = parameters.PublisherId;
        _user = parameters.User;
        _bookRepository = bookRepository;
        _navigationService = navigationService;

        if (parameters.Window is UserWindow)
            MyBookShow();
        else if (parameters.Window is BookCatalogWindow)
            Show();
        else if (parameters.Window is BookSearchWindow)
            BookSearchShow();
    }

    private void BookSearchShow()
    {
        var books = _bookRepository.SearchBooks(_sort);
        ShowBooks(books);
    }

    private void MyBookShow()
    {
        var books = _bookRepository.GetMyBooks(_user.id_user, _sort);
        ShowBooks(books);
    }

    private void Show()
    {
        var books = _bookRepository.GetFilteredBooks(_genreId, _year, _language, _authorId, _publisherId, _sort);
        ShowBooks(books);
    }

    public void CreateBookStackPanel(Book book)
    {
        string baseDirectory = AppContext.BaseDirectory;
        string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", book.Image));

        var stackPanel = new StackPanel
        {
            Margin = new Thickness(0, 10, 10, 10),
            Orientation = Orientation.Horizontal
        };

        var border = new Border
        {
            BorderBrush = Brushes.White,
            BorderThickness = new Thickness(2),
            Margin = new Thickness(0, 0, 0, 10),
            Child = stackPanel
        };

        var image = new Image
        {
            Width = 100,
            Height = 100,
            Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute))
        };

        var textBlock = new TextBlock
        {
            Text = book.Name,
            MinHeight = 50,
            Width = 400,
            FontFamily = new FontFamily("Arial"),
            FontSize = 16,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            Foreground = Brushes.White
        };

        var button = new Button
        {
            Content = "Переглянути",
            Foreground = Brushes.White,
            Background = Brushes.Transparent,
            Height = 100,
            Width = 200,
            Tag = book.id_book
        };

        button.Click += ViewBookButton_Click;

        stackPanel.Children.Add(image);
        stackPanel.Children.Add(textBlock);
        stackPanel.Children.Add(button);

        BookCatalogStackPanel.Children.Add(border);
    }

    private void ViewBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not int bookId)
            return;

        var book = _bookRepository.GetById(bookId);
        if (book == null)
            return;

        Window parentWindow = Window.GetWindow(this);
        _navigationService.NavigateToWithoutClosing<BookInfoWindow>(parentWindow, book, parentWindow, _user);
    }

    private void ShowBooks(List<Book> books)
    {
        BookCatalogStackPanel.Children.Clear();
        foreach (var book in books)
        {
            CreateBookStackPanel(book);
        }
    }
}
