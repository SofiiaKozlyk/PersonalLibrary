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

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookSearchWindow.xaml
    /// </summary>
    public partial class BookSearchWindow : Window
    {
        private User User;
        public BookSearchWindow(User user)
        {
            InitializeComponent();
            User = user;
            if (User.Status.Trim() != "Admin")
            {
                ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
                windowSelectedItem.IsEnabled = false;
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            BookCatalogFrame.Content = new BookCatalogPage(SearchText.Text, "Усі", "Усі", "Усі", "Усі", "Усі", this, User);
        }

        private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WindowComboBox.SelectedIndex == 0)
            {
                UserWindow userWindow = new UserWindow(User);
                this.Visibility = Visibility.Hidden;
                userWindow.Show();
            }
            else if (WindowComboBox.SelectedIndex == 1)
            {
                BookCatalogWindow bookCatalogWindow = new BookCatalogWindow(User);
                this.Visibility = Visibility.Hidden;
                bookCatalogWindow.Show();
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
    }
}
