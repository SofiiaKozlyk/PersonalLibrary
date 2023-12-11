using Azure;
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
    /// Логика взаимодействия для AddAuthorPage.xaml
    /// </summary>
    public partial class AddAuthorPage : Page
    {
        public AddAuthorPage()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Author> authorList = new List<Author>();
                authorList = db.Author.FromSqlRaw($"SELECT * FROM Author WHERE FirstName = \'{FirstNameText.Text}\' AND LastName = \'{LastNameText.Text}\'").ToList();
                string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
                string datePattern = @"^(0[1-9]|[12][0-9]|3[01])\.(0[1-9]|1[0-2])\.\d{4}$";
                DateTime today = DateTime.Today;
                DateTime date;
                if (string.IsNullOrEmpty(FirstNameText.Text) ||
                    string.IsNullOrEmpty(LastNameText.Text) ||
                   string.IsNullOrEmpty(BirthdayText.Text) ||
                    string.IsNullOrEmpty(CountryText.Text))
                {
                    MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(FirstNameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели ім'я автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(LastNameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели прізвище автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(BirthdayText.Text, datePattern) || !(DateTime.TryParse(BirthdayText.Text, out date) && date < today))
                {
                    MessageBox.Show("Ви неправильно ввели день народження автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(CountryText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели країну автора!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (authorList.Count > 0)
                {
                    MessageBox.Show("Такий автор вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    db.Database.ExecuteSqlRaw($"EXEC procAddAuthor @firstName = \'{FirstNameText.Text}\', @lastName = \'{LastNameText.Text}\', @birthday = \'{BirthdayText.Text}\', @country = \'{CountryText.Text}\'");
                    
                }


            }







        }

        static bool IsValidStr(string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
        }







    }
}
