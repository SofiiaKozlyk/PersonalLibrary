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
        public BookInfoWindow(Book book, Window window, User user)
        {
            InitializeComponent();
            Window = window;
            User = user;
            string baseDirectory = AppContext.BaseDirectory;
            string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", book.Image);
            fullPath = System.IO.Path.GetFullPath(fullPath);
            BookImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
            BookName.Text = book.Name;
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Author> author = db.Author.FromSqlInterpolated($"SELECT * FROM [Author] WHERE id_author = {book.id_author}").ToList();
                string authorName = $"{author[0].FirstName.Replace(" ", "").Replace("\r", "").Replace("\n", "")} {author[0].LastName.Replace(" ", "").Replace("\r", "").Replace("\n", "")}";
                BookAuthor.Text = $"{authorName}";
                List<Genre> genre = db.Genre.FromSqlInterpolated($"SELECT * FROM [Genre] WHERE id_genre = {book.id_genre}").ToList();
                BookGenre.Text = $"{genre[0].Name}";
                List<ClassLibrary.Publisher> publisher = db.Publisher.FromSqlInterpolated($"SELECT * FROM [Publisher] WHERE id_publisher = {book.id_publisher}").ToList();
                BookPublisher.Text = $"{publisher[0].Name}";
            }
            BookDescription.Text = book.Description;
            BookPublicationYear.Text = $"{book.PublicationYear}";
            BookLanguage.Text = book.Language;

        }

        private void ButtonClick_Click(object sender, RoutedEventArgs e)
        {
            if(Window is UserWindow)
            {
                UserWindow userWindow = (UserWindow)Window;
                this.Visibility = Visibility.Hidden;
                userWindow.BookCatalogFrame.Content = new BookCatalogPage("Від А до Я", "Усі", "Усі", "Усі", "Усі", "Усі", userWindow, User);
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
    }
}
