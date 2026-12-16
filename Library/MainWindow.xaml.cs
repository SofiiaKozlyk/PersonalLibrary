using ClassLibrary;
using ClassLibrary.Entities;
using ClassLibrary.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace Library;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void RegistrationButton_Click(object sender, RoutedEventArgs e)
    {
        using (ApplicationContext db = new ApplicationContext())
        {
            List<User> userList = new List<User>();
            userList = db.User.FromSqlRaw($"SELECT * FROM [User] WHERE [User].Login = \'{LoginText.Text}\' OR Email = \'{EmailText.Text}\'").ToList();
            string namePattern = @"^[А-ЩЬЮЯҐЄIІЇ][а-щьюяґєії']*$";
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            string datePattern = @"^(0[1-9]|[12][0-9]|3[01])\.(0[1-9]|1[0-2])\.\d{4}$";
            DateTime today = DateTime.Today;
            DateTime date;
            if (string.IsNullOrEmpty(FirstNameText.Text) ||
                string.IsNullOrEmpty(LastNameText.Text) ||
                string.IsNullOrEmpty(LoginText.Text) ||
                string.IsNullOrEmpty(PasswordBox.Password) ||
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
                string passwordHash = PasswordHasher.Hash(PasswordBox.Password);
                db.Database.ExecuteSqlInterpolated(
                    $@"EXEC procAddUser
                        @login = {LoginText.Text},
                        @password = {passwordHash},
                        @firstName = {FirstNameText.Text},
                        @lastName = {LastNameText.Text},
                        @email = {EmailText.Text},
                        @birthday = {formattedDate},
                        @registrationDate = {DateTime.Today}");
                MessageBox.Show("Користувача зареєстровано!", "Успішно", MessageBoxButton.OK, MessageBoxImage.Information);
                var user = db.User.FirstOrDefault(u => u.Login == LoginText.Text);
                if (user != null && PasswordHasher.Verify(PasswordBox.Password, user.Password))
                {
                    var userWindow = new UserWindow(user);
                    userWindow.Show();
                    Close();
                }
            }
        }
    }

    private void HasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    static bool IsValidStr(string str, string pattern)
    {
        return Regex.IsMatch(str, pattern);
    }
}
