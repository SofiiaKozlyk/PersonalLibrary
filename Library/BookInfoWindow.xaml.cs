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
}
