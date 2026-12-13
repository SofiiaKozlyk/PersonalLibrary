using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Library;

public partial class BookCatalogPage : Page
{
    private string Sort;
    private int? GenreId;
    private int? Year;
    private string Language;
    private int? AuthorId;
    private int? PublisherId;
    private User User;
    private readonly BookRepository _bookRepository = new();

    public BookCatalogPage(string sortItem, int? genreId, int? year, string language, int? authorId, int? publisherId, Window window, User user)
    {
        InitializeComponent();
        Sort = sortItem;
        GenreId = genreId;
        Year = year;
        Language = language;
        AuthorId = authorId;
        PublisherId = publisherId;
        User = user;
        if(window is UserWindow)
        {
            MyBookShow();
        }
        else if(window is BookCatalogWindow)
        {
            Show();
        }
        else if (window is BookSearchWindow)
        {
            BookSearchShow();
        }
    }

    private void BookSearchShow()
    {
        var books = _bookRepository.SearchBooks(Sort);
        ShowBooks(books);
    }

    private void MyBookShow()
    {
        var books = _bookRepository.GetMyBooks(User.id_user, Sort);
        ShowBooks(books);
    }

    private void Show()
    {
        var books = _bookRepository.GetFilteredBooks(GenreId, Year, Language, AuthorId, PublisherId, Sort);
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

        var book = _bookRepository.GetBookById(bookId);
        if (book == null)
            return;

        Window parentWindow = Window.GetWindow(this);
        var bookInfoWindow = new BookInfoWindow(book, parentWindow, User);

        parentWindow.Visibility = Visibility.Hidden;
        bookInfoWindow.Show();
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
