using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookInfoWindow.xaml
    /// </summary>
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
                List<ClassLibrary.Publisher> publisher = db.Publisher.FromSqlInterpolated($"SELECT * FROM [Publisher] WHERE id_publisher = {Book.id_publisher}").ToList();
                BookPublisher.Text = $"{publisher[0].Name}";


                List<AddBook> addBook = db.AddBook.FromSqlInterpolated($"SELECT * FROM [AddBook] WHERE id_user = {User.id_user} AND id_book = {Book.id_book}").ToList();
                if (addBook.Count > 0)
                {
                    AddButton.IsEnabled = false;
                    //AddButton.Foreground = new SolidColorBrush(Colors.DarkGray);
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
                userWindow.BookCatalogFrame.Content = new BookCatalogPage($"{sortSelectedItem.Content}", "Усі", "Усі", "Усі", "Усі", "Усі", userWindow, User);
                userWindow.Show();
            }
            else if(Window is BookCatalogWindow)
            {
                BookCatalogWindow bookCatalogWindow = (BookCatalogWindow)Window;
                this.Visibility = Visibility.Hidden;
                ComboBoxItem sortSelectedItem = (ComboBoxItem)bookCatalogWindow.SortComboBox.Items[bookCatalogWindow.SortComboBox.SelectedIndex];
                ComboBoxItem genresSelectedItem = (ComboBoxItem)bookCatalogWindow.genresComboBox.Items[bookCatalogWindow.genresComboBox.SelectedIndex];
                ComboBoxItem booksYearSelectedItem = (ComboBoxItem)bookCatalogWindow.booksYearComboBox.Items[bookCatalogWindow.booksYearComboBox.SelectedIndex];
                ComboBoxItem booksLanguageSelectedItem = (ComboBoxItem)bookCatalogWindow.booksLanguageComboBox.Items[bookCatalogWindow.booksLanguageComboBox.SelectedIndex];
                ComboBoxItem authorsSelectedItem = (ComboBoxItem)bookCatalogWindow.authorsComboBox.Items[bookCatalogWindow.authorsComboBox.SelectedIndex];
                ComboBoxItem publishersSelectedItem = (ComboBoxItem)bookCatalogWindow.publishersComboBox.Items[bookCatalogWindow.publishersComboBox.SelectedIndex];
                bookCatalogWindow.BookCatalogFrame.Content = new BookCatalogPage(sortSelectedItem.Content.ToString(), genresSelectedItem.Content.ToString(), booksYearSelectedItem.Content.ToString(), booksLanguageSelectedItem.Content.ToString(), authorsSelectedItem.Content.ToString(), publishersSelectedItem.Content.ToString(), bookCatalogWindow, User);
                bookCatalogWindow.Show();
            }
            else if (Window is BookSearchWindow)
            {
                BookSearchWindow bookSearchWindow = (BookSearchWindow)Window;
                this.Visibility = Visibility.Hidden;
                TextBox searchTextBox = bookSearchWindow.SearchText;
                bookSearchWindow.BookCatalogFrame.Content = new BookCatalogPage(searchTextBox.Text, "Усі", "Усі", "Усі", "Усі", "Усі", bookSearchWindow, User);
                bookSearchWindow.Show();
            }

            /*this.Visibility = Visibility.Hidden;
            //ComboBoxItem selectedItem = (ComboBoxItem)this.window.SortComboBox.Items[this.window.SortComboBox.SelectedIndex];

            ComboBoxItem sortSelectedItem = (ComboBoxItem)this.window.SortComboBox.Items[this.window.SortComboBox.SelectedIndex];
            ComboBoxItem genresSelectedItem = (ComboBoxItem)this.window.genresComboBox.Items[this.window.genresComboBox.SelectedIndex];
            ComboBoxItem booksYearSelectedItem = (ComboBoxItem)this.window.booksYearComboBox.Items[this.window.booksYearComboBox.SelectedIndex];
            ComboBoxItem booksLanguageSelectedItem = (ComboBoxItem)this.window.booksLanguageComboBox.Items[this.window.booksLanguageComboBox.SelectedIndex];
            ComboBoxItem authorsSelectedItem = (ComboBoxItem)this.window.authorsComboBox.Items[this.window.authorsComboBox.SelectedIndex];
            ComboBoxItem publishersSelectedItem = (ComboBoxItem)this.window.publishersComboBox.Items[this.window.publishersComboBox.SelectedIndex];
            this.window.BookCatalogFrame.Content = new BookCatalogPage(sortSelectedItem.Content.ToString(), genresSelectedItem.Content.ToString(), booksYearSelectedItem.Content.ToString(), booksLanguageSelectedItem.Content.ToString(), authorsSelectedItem.Content.ToString(), publishersSelectedItem.Content.ToString());



            //this.window.BookCatalogFrame.Content = new BookCatalogPage(selectedItem.Content.ToString());
            this.window.Show();*/
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                /*List<AddBook> addBook = db.AddBook.FromSqlInterpolated($"SELECT * FROM [AddBook] WHERE id_user = {User.id_user} AND id_book = {Book.id_book}").ToList();
                if (!(addBook.Count > 0))
                {
                    AddButton.Foreground = new SolidColorBrush(Colors.DarkGray);
                }
                else
                {
                    ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
                    db.Database.ExecuteSqlRaw($"INSERT INTO [AddBook] ([id_user], [id_book], [Status]) Values ('{User.id_user}', '{Book.id_book}', '{bookStatusSelectedItem.Content}')");
                }*/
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
                /*ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
                db.Database.ExecuteSqlRaw($"UPDATE [AddBook] SET Status = '{bookStatusSelectedItem.Content}' WHERE id_user = {User.id_user} AND id_book = {Book.id_book}");*/
            }
        }
    }
}
