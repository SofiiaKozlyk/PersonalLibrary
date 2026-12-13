using ClassLibrary;
using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Library;

public partial class BookCatalogPage : Page
{
    private TextBox[] textBoxes;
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

    public void CreateBookStackPanel(string url, int i, string text)
    {
        var stackPanel = new StackPanel();
        stackPanel.Name = $"StackPanel{i}";
        stackPanel.Margin = new Thickness(0, 10, 10, 10);
        stackPanel.Orientation = Orientation.Horizontal;
        textBoxes[i] = new TextBox();
        textBoxes[i].Text = text;
        textBoxes[i].MinHeight = 50;
        textBoxes[i].Width = 400;
        textBoxes[i].FontFamily = new FontFamily("Arial");
        textBoxes[i].FontSize = 16;
        textBoxes[i].HorizontalAlignment = HorizontalAlignment.Center;
        textBoxes[i].VerticalAlignment = VerticalAlignment.Center;
        textBoxes[i].TextAlignment = TextAlignment.Center;
        textBoxes[i].Background = new SolidColorBrush(Colors.Transparent);
        textBoxes[i].Foreground = new SolidColorBrush(Colors.White);
        textBoxes[i].IsReadOnly = true;
        Border border = new Border();
        border.BorderBrush = Brushes.White;
        border.BorderThickness = new Thickness(2);
        border.Child = stackPanel;
        textBoxes[i].BorderThickness = new Thickness(0);
        border.Margin = new Thickness(0, 0, 0, 10);

        Button button = new Button();
        button.Content = "Переглянути";
        button.Foreground = new SolidColorBrush(Colors.White);
        button.Background = new SolidColorBrush(Colors.Transparent);
        button.Height = 100;
        button.Width = 200;
        button.Click += Button_Click;
        button.Name = $"Button{i}";

        System.Windows.Controls.Image image = new System.Windows.Controls.Image();
        image.Width = 100;
        image.Height = 100;
        image.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(url));
        stackPanel.Children.Add(image);
        stackPanel.Children.Add(textBoxes[i]);
        stackPanel.Children.Add(button);
        BookCatalogStackPanel.Children.Add(border);
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        Button button = sender as Button;
        if (button.Name.StartsWith("Button") && int.TryParse(button.Name.Substring(6), out int number))
        {
            using (ApplicationContext db = new ApplicationContext())
            {

                List<Book> book = db.Book.FromSqlInterpolated($"SELECT * FROM [Book] WHERE Name = {textBoxes[number].Text}").ToList();
                Window parentWindow = Window.GetWindow(this);
                var bookInfoWindow = new BookInfoWindow(book[0], parentWindow, User);
                parentWindow.Visibility = Visibility.Hidden;
                bookInfoWindow.Show();
            }
        }
    }

    private void ShowBooks(List<Book> books)
    {
        textBoxes = new TextBox[books.Count];
        string baseDirectory = AppContext.BaseDirectory;
        for (int i = 0; i < books.Count; i++)
        {
            Book book = books[i];
            string fullPath = Path.GetFullPath(
                Path.Combine(
                    baseDirectory,
                    "..", "..", "..", "..",
                    book.Image));

            CreateBookStackPanel(fullPath, i, book.Name);
        }
    }
}
