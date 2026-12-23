using ClassLibrary.Entities;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class ShowWindow : Window
{
    private readonly User _user;

    public ShowWindow(User user)
    {
        InitializeComponent();

        _user = user;

        if (TablesComboBox.SelectedItem is ComboBoxItem tableItem &&
            ActionsComboBox.SelectedItem is ComboBoxItem actionItem)
        {
            DataGridFrame.Content = new ShowPage(
                TableName(tableItem.Content.ToString()),
                actionItem.Content.ToString());
        }
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Window? window = WindowComboBox.SelectedIndex switch
        {
            0 => new UserWindow(_user),
            1 => new BookCatalogWindow(_user),
            2 => new BookSearchWindow(_user),
            4 => new MainWindow(),
            _ => null
        };

        if (window == null)
            return;

        window.Show();
        Close();
    }

    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        if (TablesComboBox.SelectedItem is not ComboBoxItem tableItem ||
            ActionsComboBox.SelectedItem is not ComboBoxItem actionItem)
        {
            MessageBox.Show("Виберіть таблицю та дію!");
            return;
        }

        string table = TableName(tableItem.Content.ToString());
        string action = actionItem.Content.ToString();
        if (action == "Додати")
        {
            DataGridFrame.Content = table switch
            {
                "Author" => new AddAuthorPage(),
                "Publisher" => new AddPublisherPage(),
                "Genre" => new AddGenrePage(),
                "Book" => new AddBookPage(),
                _ => null
            };

            if (DataGridFrame.Content == null)
            {
                MessageBox.Show("Ви не можете додавати користувачів та вибрані ними книги!", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return;
        }

        if (action == "Статистика")
        {
            DataGridFrame.Content = new ShowStatisticsPage();
            return;
        }

        DataGridFrame.Content = new ShowPage(table, action);
    }

    private string TableName(string name)
    {
        return name switch
        {
            "Автори" => "Author",
            "Видавництва" => "Publisher",
            "Жанри" => "Genre",
            "Користувачі" => "User",
            "Книги" => "Book",
            _ => "AddBook"
        };
    }
}
