using ClassLibrary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using Application = System.Windows.Application;

namespace Library
{
    public partial class BookCatalogPage : Page
    {
        private TextBox[] textBoxes;
        private string Sort;
        private string Genre;
        private string Year;
        private string Language;
        private string Author;
        private string Publisher;
        private User User;
        public BookCatalogPage(string sortItem, string genreItem, string yearItem, string languageItem, string authorItem, string publisherItem, Window window, User user)
        {
            InitializeComponent();
            Sort = sortItem;
            Genre = genreItem;
            Year = yearItem;
            Language = languageItem;
            Author = authorItem;
            Publisher = publisherItem;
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
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = new List<Book>();
                books = db.Book.FromSqlRaw($"SELECT Book.* FROM Book " +
                    $"INNER JOIN Genre ON Genre.id_genre = Book.id_genre " +
                    $"INNER JOIN Author ON Author.id_author = Book.id_author " +
                    $"INNER JOIN Publisher ON Publisher.id_publisher = Book.id_publisher " +
                    $"WHERE Book.Name LIKE '%{Sort}%' OR Book.Description LIKE '%{Sort}%' OR " +
                    $"Author.FirstName LIKE '%{Sort}%' OR Author.LastName LIKE '%{Sort}%' OR Genre.Name LIKE '%{Sort}%'").ToList();
                textBoxes = new TextBox[books.Count];
                string baseDirectory = AppContext.BaseDirectory;
                int i = 0;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    CreateBookStackPanel(fullPath, i, b.Name);
                    i++;
                }
            }
        }
        private void MyBookShow()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = new List<Book>();
                if(Sort == "Усі")
                {
                    books = db.Book.FromSqlRaw($"SELECT Book.* FROM Book INNER JOIN AddBook ON AddBook.id_book = Book.id_book WHERE AddBook.id_user = {User.id_user}").ToList();
                }
                else
                {
                    books = db.Book.FromSqlRaw($"SELECT Book.* FROM Book INNER JOIN AddBook ON AddBook.id_book = Book.id_book WHERE AddBook.id_user = {User.id_user} AND AddBook.Status = \'{Sort}\'").ToList();
                }
                textBoxes = new TextBox[books.Count];
                string baseDirectory = AppContext.BaseDirectory;
                int i = 0;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    CreateBookStackPanel(fullPath, i, b.Name);
                    i++;
                }
            }
        }
        private void Show()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Book> books = new List<Book>();
                string sort, genre, year, language, author, publisher;
                if(Genre == "Усі")
                {
                    genre = "";
                }
                else
                {
                    genre = $"WHERE Genre.Name = \'{Genre}\'";
                }
                if (Year == "Усі")
                {
                    year = "";
                }
                else if(genre == "")
                {
                    year = $"WHERE Book.PublicationYear = {Year}";
                }
                else
                {
                    year = $"AND Book.PublicationYear = {Year}";
                }
                if (Language == "Усі")
                {
                    language = "";
                }
                else if (genre == "" && year == "")
                {
                    language = $"WHERE Book.Language = \'{Language}\'";
                }
                else
                {
                    language = $"AND Book.Language = \'{Language}\'";
                }
                if (Author == "Усі")
                {
                    author = "";
                }
                else if (genre == "" && year == "" && language == "")
                {
                    string[] authorNames = Author.Split(' ');
                    author = $"WHERE Author.LastName = \'{authorNames[0]}\' AND Author.FirstName = \'{authorNames[1]}\'";
                }
                else
                {
                    string[] authorNames = Author.Split(' ');
                    author = $"AND Author.LastName = \'{authorNames[0]}\' AND Author.FirstName = \'{authorNames[1]}\'";
                }
                if (Publisher == "Усі")
                {
                    publisher = "";
                }
                else if (genre == "" && year == "" && language == "" && author == "")
                {
                    publisher = $"WHERE Publisher.Name = \'{Publisher}\'";
                }
                else
                {
                    publisher = $"AND Publisher.Name = \'{Publisher}\'";
                }
                if (Sort == "Від А до Я")
                {
                    sort = "ASC";
                }
                else
                {
                    sort = "DESC";
                }
                books = db.Book.FromSqlRaw($"SELECT Book.* FROM Book INNER JOIN Genre ON Genre.id_genre = Book.id_genre INNER JOIN Author ON Author.id_author = Book.id_author INNER JOIN Publisher ON Publisher.id_publisher = Book.id_publisher {genre} {year} {language} {author} {publisher} ORDER BY Book.Name {sort}").ToList();
                textBoxes = new TextBox[books.Count];
                string baseDirectory = AppContext.BaseDirectory;
                int i = 0;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    CreateBookStackPanel(fullPath, i, b.Name);
                    i++;
                }
            }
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
    }
}
