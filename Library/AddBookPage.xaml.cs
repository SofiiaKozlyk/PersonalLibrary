using ClassLibrary;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для AddBookPage.xaml
    /// </summary>
    public partial class AddBookPage : Page
    {
        public AddBookPage()
        {
            InitializeComponent();
            AddComboBoxItems();
        }

        private void AddComboBoxItems()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var genres = db.Genre.FromSqlRaw("SELECT * FROM Genre ORDER BY Name ASC").ToList();
                var authors = db.Author.FromSqlRaw("SELECT * FROM Author ORDER BY LastName ASC").ToList();
                var publishers = db.Publisher.FromSqlRaw("SELECT * FROM Publisher ORDER BY Name ASC").ToList();
                for (int i = 0; i < genres.Count; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{genres[i].Name.Trim()}";
                    GenreComboBox.Items.Add(item);
                }
                for (int i = 0; i < authors.Count; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{authors[i].LastName.Trim()} {authors[i].FirstName.Trim()}";
                    AuthorComboBox.Items.Add(item);
                }
                for (int i = 0; i < publishers.Count; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{publishers[i].Name.Trim()}";
                    PublisherComboBox.Items.Add(item);
                }
            }
        }




        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Book> bookList = new List<Book>();
                bookList = db.Book.FromSqlRaw($"SELECT * FROM Book WHERE Name = \'{NameText.Text}\'").ToList();
                string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
                string datePattern = @"^(0[1-9]|[12][0-9]|3[01])\.(0[1-9]|1[0-2])\.\d{4}$";
                if (string.IsNullOrEmpty(ImageText.Text) ||
                    string.IsNullOrEmpty(NameText.Text) ||
                   string.IsNullOrEmpty(DescriptionText.Text) ||
                    string.IsNullOrEmpty(LanguageText.Text) ||
                    string.IsNullOrEmpty(PublicationYearText.Text))
                {
                    MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(ImageText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели ім'я автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(NameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели прізвище автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(LanguageText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели мову!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(PublicationYearText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели рік публікації!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (bookList.Count > 0)
                {
                    MessageBox.Show("Такий автор вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    ComboBoxItem genreSelectedItem = (ComboBoxItem)GenreComboBox.Items[GenreComboBox.SelectedIndex];
                    ComboBoxItem authorSelectedItem = (ComboBoxItem)AuthorComboBox.Items[AuthorComboBox.SelectedIndex];
                    string[] authorNames = authorSelectedItem.Content.ToString().Split(' ');
                    ComboBoxItem publisherSelectedItem = (ComboBoxItem)PublisherComboBox.Items[PublisherComboBox.SelectedIndex];
                    var genres = db.Genre.FromSqlRaw($"SELECT * FROM Genre WHERE Genre.Name = '{genreSelectedItem.Content}'").ToList();
                    var authors = db.Author.FromSqlRaw($"SELECT * FROM Author WHERE Author.LastName = '{authorNames[0]}' AND Author.FirstName = '{authorNames[1]}'").ToList();
                    var publishers = db.Publisher.FromSqlRaw($"SELECT * FROM Publisher WHERE Publisher.Name = '{publisherSelectedItem.Content}'").ToList();

                    db.Database.ExecuteSqlRaw($"EXEC procAddBook @image = \'{ImageText.Text}\', @name = \'{NameText.Text}\', " +
                        $"@description = \'{DescriptionText.Text}\', @language = \'{LanguageText.Text}\', " +
                        $"@publicationYear = '{PublicationYearText.Text}', @idGenre = '{genres[0].id_genre}', " +
                        $"@idPublisher = '{publishers[0].id_publisher}', @idAuthor = '{authors[0].id_author}'");

                }


            }



        }



        static bool IsValidStr(string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
        }








    }
}
