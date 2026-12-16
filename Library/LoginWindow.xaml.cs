using ClassLibrary;
using ClassLibrary.Helpers;
using System.Linq;
using System.Windows;

namespace Library;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginText.Text.Trim();
        string password = PasswordBox.Password;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введіть логін і пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new ApplicationContext();
        var user = db.User.FirstOrDefault(u => u.Login == login);
        if (user == null || !PasswordHasher.Verify(password, user.Password))
        {
            MessageBox.Show("Неправильний логін або пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Gradual migration of an old password to BCrypt
        if (!PasswordHasher.IsHashed(user.Password))
        {
            user.Password = PasswordHasher.Hash(password);
            db.SaveChanges();
        }

        var userWindow = new UserWindow(user);
        userWindow.Show();
        Close();
    }
    private void NotHasAccountButton_Click(object sender, RoutedEventArgs e)
    {
        var mainWindow = new MainWindow();
        mainWindow.Show();
        Close();
    }
}
