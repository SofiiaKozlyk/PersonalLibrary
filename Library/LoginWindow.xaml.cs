using ClassLibrary;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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
using static System.Net.Mime.MediaTypeNames;

namespace Library
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        public List<User> user;
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                user = db.User.FromSqlInterpolated($"SELECT * FROM [User] WHERE Login = {LoginText.Text} AND Password = {PasswordText.Text}").ToList();
                if (user.Count > 0)
                {
                    MessageBox.Show("Користувача знайдено!", "Успішно", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserWindow userWindow = new UserWindow(user[0]);
                    this.Visibility = Visibility.Hidden;
                    userWindow.Show();
                }
                else
                {
                    MessageBox.Show("Такого користувача немає!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }
        private void NotHasAccountButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Visibility = Visibility.Hidden;
            mainWindow.Show();
        }
    }
}
