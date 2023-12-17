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
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //Show();
        }

        private void HasAccountButton_Click(object sender, RoutedEventArgs e)
        {
            /*BookCatalogWindow loginWindow = new BookCatalogWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();*/

            LoginWindow loginWindow = new LoginWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();

            /*ShowWindow loginWindow = new ShowWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();*/
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<User> userList = new List<User>();
                userList = db.User.FromSqlRaw($"SELECT * FROM [User] WHERE User.Login = \'{LoginText.Text}\' OR Email = \'{EmailText.Text}\'").ToList();
                string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                string datePattern = @"^(0[1-9]|[12][0-9]|3[01])\.(0[1-9]|1[0-2])\.\d{4}$";
                DateTime today = DateTime.Today;
                DateTime date;
                if (string.IsNullOrEmpty(FirstNameText.Text) ||
                    string.IsNullOrEmpty(LastNameText.Text) ||
                    string.IsNullOrEmpty(LoginText.Text) ||
                    string.IsNullOrEmpty(PasswordText.Text) ||
                    string.IsNullOrEmpty(BirthdayText.Text))
                {
                    MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(FirstNameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели своє ім'я!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(LastNameText.Text, namePattern))
                {
                    MessageBox.Show("Ви неправильно ввели своє прізвище!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(EmailText.Text, emailPattern))
                {
                    MessageBox.Show("Ви неправильно ввели свою електронну адресу!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (!IsValidStr(BirthdayText.Text, datePattern) || !(DateTime.TryParse(BirthdayText.Text, out date) && date < today))
                {
                    MessageBox.Show("Ви неправильно ввели свій день народження!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (userList.Count > 0)
                {
                    MessageBox.Show("Користувач з таким логіном/електронною адресою вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    DateTime currentDate = DateTime.Now;
                    string formattedDate = currentDate.ToString("dd.MM.yyyy");
                    db.Database.ExecuteSqlRaw($"EXEC procAddUser @login = '{LoginText.Text}', @password = '{PasswordText.Text}', " +
                        $"@firstName = \'{FirstNameText.Text}\', @firstName = '{LastNameText.Text}', @email = \'{EmailText.Text}\', " +
                        $"@birthday = \'{@BirthdayText.Text}\', @registrationDate = '{formattedDate}'");
                    MessageBox.Show("Користувача зареєстровано!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    List<User> user = db.User.FromSqlInterpolated($"SELECT * FROM [User] WHERE Login = {LoginText.Text} AND Password = {PasswordText.Text}").ToList();
                    if (user.Count > 0)
                    {
                        UserWindow userWindow = new UserWindow(user[0]);
                        this.Visibility = Visibility.Hidden;
                        userWindow.Show();
                    }
                }


            }















        }




        static bool IsValidStr(string str, string pattern)
        {
            return Regex.IsMatch(str, pattern);
        }



    }
}
