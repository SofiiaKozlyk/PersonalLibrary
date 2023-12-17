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
    /// Логика взаимодействия для AddPublisherPage.xaml
    /// </summary>
    public partial class AddPublisherPage : Page
    {
        public AddPublisherPage()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Publisher> publisherList = new List<Publisher>();
                publisherList = db.Publisher.FromSqlRaw($"SELECT * FROM Publisher WHERE Name = \'{NameText.Text}\' OR Email = \'{EmailText.Text}\'").ToList();
                string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                if (string.IsNullOrEmpty(NameText.Text) ||
                    string.IsNullOrEmpty(EmailText.Text) ||
                    string.IsNullOrEmpty(CountryText.Text))
                {
                    MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(NameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели назву видавництва!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(EmailText.Text, emailPattern))
                {
                    MessageBox.Show("Ви неправильно ввели електронну адресу видавництва!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(CountryText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели країну видавництва!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (publisherList.Count > 0)
                {
                    MessageBox.Show("Таке видавництво вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    db.Database.ExecuteSqlRaw($"EXEC procAddPublisher @name = \'{NameText.Text}\', @email = \'{EmailText.Text}\', @country = \'{CountryText.Text}\'");

                }


            }
        }


        static bool IsValidStr(string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
        }






    }
}
