using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClassLibrary;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library;

public partial class BookInfoWindow : Window
{
    private Window Window;
    private User User;
    private Book Book;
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
        using (ApplicationContext db = new ApplicationContext())
        {
            List<Author> author = db.Author.FromSqlInterpolated($"SELECT * FROM [Author] WHERE id_author = {Book.id_author}").ToList();
            string authorName = $"{author[0].FirstName.Replace(" ", "").Replace("\r", "").Replace("\n", "")} {author[0].LastName.Replace(" ", "").Replace("\r", "").Replace("\n", "")}";
            BookAuthor.Text = $"{authorName}";
            List<Genre> genre = db.Genre.FromSqlInterpolated($"SELECT * FROM [Genre] WHERE id_genre = {Book.id_genre}").ToList();
            BookGenre.Text = $"{genre[0].Name}";
            List<Publisher> publisher = db.Publisher.FromSqlInterpolated($"SELECT * FROM [Publisher] WHERE id_publisher = {Book.id_publisher}").ToList();
            BookPublisher.Text = $"{publisher[0].Name}";
            List<AddBook> addBook = db.AddBook.FromSqlInterpolated($"SELECT * FROM [AddBook] WHERE id_user = {User.id_user} AND id_book = {Book.id_book}").ToList();
            if (addBook.Count > 0)
            {
                AddButton.IsEnabled = false;
            }
        }
        BookDescription.Text = Book.Description;
        BookPublicationYear.Text = $"{Book.PublicationYear}";
        BookLanguage.Text = Book.Language;
    }

    private void ReturnButton_Click(object sender, RoutedEventArgs e)
    {
        if(Window is UserWindow)
        {
            UserWindow userWindow = (UserWindow)Window;
            this.Visibility = Visibility.Hidden;
            ComboBoxItem sortSelectedItem = (ComboBoxItem)userWindow.BookStatusComboBox.Items[userWindow.BookStatusComboBox.SelectedIndex];
            userWindow.BookCatalogFrame.Content = new BookCatalogPage($"{sortSelectedItem.Content}", null, null, "Усі", null, null, userWindow, User);
            userWindow.Show();
        }
        else if(Window is BookCatalogWindow)
        {
            BookCatalogWindow bookCatalogWindow = (BookCatalogWindow)Window;
            this.Visibility = Visibility.Hidden;

            string sort = ((ComboBoxItem)bookCatalogWindow.SortComboBox.SelectedItem).Content.ToString();
            int? genreId = ((ComboBoxItem)bookCatalogWindow.genresComboBox.SelectedItem).Tag as int?;
            int? year = int.TryParse(
                ((ComboBoxItem)bookCatalogWindow.booksYearComboBox.SelectedItem).Content.ToString(),
                out int parsedYear) ? parsedYear : null;

            string language = ((ComboBoxItem)bookCatalogWindow.booksLanguageComboBox.SelectedItem).Tag as string;
            int? authorId = ((ComboBoxItem)bookCatalogWindow.authorsComboBox.SelectedItem).Tag as int?;
            int? publisherId = ((ComboBoxItem)bookCatalogWindow.publishersComboBox.SelectedItem).Tag as int?;

            bookCatalogWindow.BookCatalogFrame.Content = new BookCatalogPage(sort, genreId, year, language, authorId, publisherId, bookCatalogWindow, User);
            bookCatalogWindow.Show();
        }
        else if (Window is BookSearchWindow)
        {
            BookSearchWindow bookSearchWindow = (BookSearchWindow)Window;
            this.Visibility = Visibility.Hidden;
            TextBox searchTextBox = bookSearchWindow.SearchText;
            bookSearchWindow.BookCatalogFrame.Content = new BookCatalogPage(searchTextBox.Text, null, null, "Усі", null, null, bookSearchWindow, User);
            bookSearchWindow.Show();
        }
    }
    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        using (ApplicationContext db = new ApplicationContext())
        {
            ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
            db.Database.ExecuteSqlRaw($"INSERT INTO [AddBook] ([id_user], [id_book], [Status]) Values ('{User.id_user}', '{Book.id_book}', '{bookStatusSelectedItem.Content}')");
            AddButton.IsEnabled = false;
        }
    }
    private void BookStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        using (ApplicationContext db = new ApplicationContext())
        {
            if(User != null)
            {
                ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
                db.Database.ExecuteSqlRaw($"UPDATE [AddBook] SET Status = '{bookStatusSelectedItem.Content}' WHERE id_user = {User.id_user} AND id_book = {Book.id_book}");
            }
        }
    }
}
