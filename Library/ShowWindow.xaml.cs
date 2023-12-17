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
    /// Логика взаимодействия для ShowWindow.xaml
    /// </summary>
    public partial class ShowWindow : Window
    {
        private User User;
        public ShowWindow(User user)
        {
            InitializeComponent();
            //TablesComboBox.SelectionChanged += TablesComboBox_SelectionChanged;
            //ActionsComboBox.SelectionChanged += ActionsComboBox_SelectionChanged;
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(TableName(tableSelectedItem.Content.ToString()), actionSelectedItem.Content.ToString());
            User = user;
        }
        private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WindowComboBox.SelectedIndex == 1)
            {
                BookCatalogWindow bookCatalogWindow = new BookCatalogWindow(User);
                this.Visibility = Visibility.Hidden;
                bookCatalogWindow.Show();
            }
            else if (WindowComboBox.SelectedIndex == 0)
            {
                UserWindow userWindow = new UserWindow(User);
                this.Visibility = Visibility.Hidden;
                userWindow.Show();
            }
            else if (WindowComboBox.SelectedIndex == 2)
            {
                BookSearchWindow bookSearchWindow = new BookSearchWindow(User);
                this.Visibility = Visibility.Hidden;
                bookSearchWindow.Show();
            }
            else if (WindowComboBox.SelectedIndex == 4)
            {
                MainWindow mainWindow = new MainWindow();
                this.Visibility = Visibility.Hidden;
                mainWindow.Show();
            }

        }

        /*private void TablesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
        }

        private void ActionsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            if (ActionsComboBox.SelectedIndex == 3)
            {
                if(tableSelectedItem.Content.ToString() == "Author")
                {
                    DataGridFrame.Content = new AddAuthorPage();
                }
                //DataGridFrame.Content = new AddAuthorPage();
            }
            else
            {
                ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
                DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
            }
        }*/

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            if (ActionsComboBox.SelectedIndex == 3)
            {
                if (tableSelectedItem.Content.ToString() == "Автори")
                {
                    DataGridFrame.Content = new AddAuthorPage();
                }
                else if (tableSelectedItem.Content.ToString() == "Видавництва")
                {
                    DataGridFrame.Content = new AddPublisherPage();
                }
                else if (tableSelectedItem.Content.ToString() == "Жанри")
                {
                    DataGridFrame.Content = new AddGenrePage();
                }
                else if (tableSelectedItem.Content.ToString() == "Книги")
                {
                    DataGridFrame.Content = new AddBookPage();
                }
                else
                {
                    MessageBox.Show("Ви не можете додавати користувачів та вибрані ними книги!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    //return "AddBook";
                }
                //DataGridFrame.Content = new AddAuthorPage();
            }
            else if (ActionsComboBox.SelectedIndex == 4)
            {
                DataGridFrame.Content = new ShowStatisticsPage();
                //DataGridFrame.Content = new AddAuthorPage();
            }
            else
            {
                ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
                DataGridFrame.Content = new ShowPage(TableName(tableSelectedItem.Content.ToString()), actionSelectedItem.Content.ToString());
            }
        }

        private string TableName(string name)
        {
            if (name == "Автори")
            {
                return "Author";
            }
            else if (name == "Видавництва")
            {
                return "Publisher";
            }
            else if (name == "Жанри")
            {
                return "Genre";
            }
            else if (name == "Користувачі")
            {
                return "User";
            }
            else if (name == "Книги")
            {
                return "Book";
            }
            else
            {
                return "AddBook";
            }
        }





    }
}
