using ClassLibrary;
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
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        private User User;
        private ComboBoxItem windowSelectedItem;
        public UserWindow(User user)
        {
            InitializeComponent();
            /*LoginWindow login = (LoginWindow)Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            FirstNameLabel.Content = $"{login.user[0].FirstName}";
            LastNameLabel.Content = $"{login.user[0].LastName}";*/
            //WindowComboBox.SelectedIndex = 0;
           // WindowComboBox.SelectionChanged += WindowComboBox_SelectionChanged;
            User = user;
            UserLoginLabel.Content = $"{User.Login}";
            UserFirstNameLabel.Content = $"{User.FirstName}";
            UserLastNameLabel.Content = $"{User.LastName}";
            UserBirthdayLabel.Content = $"{User.Birthday}";
            UserRegistrationDateLabel.Content = $"{User.RegistrationDate}";
            BookCatalogFrame.Content = new BookCatalogPage("Від А до Я", "Усі", "Усі", "Усі", "Усі", "Усі", this, User);


        }
        private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[WindowComboBox.SelectedIndex];
            if (WindowComboBox.SelectedIndex == 1)
            {
                BookCatalogWindow bookCatalogWindow = new BookCatalogWindow(User);
                this.Visibility = Visibility.Hidden;
                bookCatalogWindow.Show();
            }
        }

    }
}
