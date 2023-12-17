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
    /// Логика взаимодействия для AddGenrePage.xaml
    /// </summary>
    public partial class AddGenrePage : Page
    {
        public AddGenrePage()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Genre> genreList = new List<Genre>();
                genreList = db.Genre.FromSqlRaw($"SELECT * FROM Genre WHERE Name = \'{NameText.Text}\'").ToList();
                string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
                //string datePattern = @"^(0[1-9]|[12][0-9]|3[01])\.(0[1-9]|1[0-2])\.\d{4}$";
                if (string.IsNullOrEmpty(NameText.Text) ||
                    string.IsNullOrEmpty(DescriptionText.Text))
                {
                    MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(NameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели назву жанру!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                /*else if (!IsValidStr(DescriptionText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели електронну пошту видавництва!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }*/
                else if (genreList.Count > 0)
                {
                    MessageBox.Show("Такий жанр вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    db.Database.ExecuteSqlRaw($"EXEC procAddGenre @name = \'{NameText.Text}\', @description = \'{DescriptionText.Text}\'");

                }


            }
        }





        static bool IsValidStr(string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
        }





    }
}
