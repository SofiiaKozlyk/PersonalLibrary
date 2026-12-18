using ClassLibrary.Entities;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class UserWindow : Window
{
    private User User;

    public UserWindow(User user)
    {
        InitializeComponent();
        User = user;
        BookStatusComboBox.SelectionChanged += BookStatusComboBox_SelectionChanged;
        if(User != null)
        {
            LoadUserInfo();
            BookCatalogFrame.Content = new BookCatalogPage("Усі", null, null, "Усі", null, null, this, User);
            if (User.Status.Trim() != "Admin")
            {
                ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
                windowSelectedItem.IsEnabled = false;
            }
        }
    }
    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (WindowComboBox.SelectedIndex == 1)
        {
            BookCatalogWindow bookCatalogWindow = new BookCatalogWindow(User);
            this.Visibility = Visibility.Hidden;
            bookCatalogWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 2)
        {
            BookSearchWindow bookSearchWindow = new BookSearchWindow(User);
            this.Visibility = Visibility.Hidden;
            bookSearchWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 3)
        {
            ShowWindow showWindow = new ShowWindow(User);
            this.Visibility = Visibility.Hidden;
            showWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 4)
        {
            MainWindow mainWindow = new MainWindow();
            this.Visibility = Visibility.Hidden;
            mainWindow.Show();
        }
    }
    private void BookStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
        BookCatalogFrame.Content = new BookCatalogPage($"{bookStatusSelectedItem.Content}", null, null, "Усі", null, null, this, User);
    }

    private void LoadUserInfo()
    {
        UserLoginLabel.Content = $"{User.Login}";
        UserFirstNameLabel.Content = $"{User.FirstName}";
        UserLastNameLabel.Content = $"{User.LastName}";
        UserBirthdayLabel.Content = $"{User.Birthday}";
        UserRegistrationDateLabel.Content = $"{User.RegistrationDate}";
    }
}
