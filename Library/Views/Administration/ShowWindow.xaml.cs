using ClassLibrary.Entities;
using Library.Services;
using Library.Views.Authentication;
using Library.Views.Authors;
using Library.Views.Books;
using Library.Views.Genres;
using Library.Views.Publishers;
using Library.Views.Users;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Administration;

public partial class ShowWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly IPageNavigationService _pageNavigationService;

    public ShowWindow(User user, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();

        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        if (TablesComboBox.SelectedItem is ComboBoxItem tableItem &&
            ActionsComboBox.SelectedItem is ComboBoxItem actionItem)
        {
            _pageNavigationService.NavigateTo<ShowPage>(DataGridFrame, TableName(tableItem.Content.ToString()), actionItem.Content.ToString());
        }
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (WindowComboBox.SelectedIndex)
        {
            case 0:
                _navigationService.NavigateTo<UserWindow>(this, _user);
                break;

            case 1:
                _navigationService.NavigateTo<BookCatalogWindow>(this, _user);
                break;

            case 2:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
                break;

            case 4:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
        }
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
            switch (table)
            {
                case "Author":
                    _pageNavigationService.NavigateTo<AddAuthorPage>(DataGridFrame);
                    break;

                case "Publisher":
                    _pageNavigationService.NavigateTo<AddPublisherPage>(DataGridFrame);
                    break;

                case "Genre":
                    _pageNavigationService.NavigateTo<AddGenrePage>(DataGridFrame);
                    break;

                case "Book":
                    _pageNavigationService.NavigateTo<AddBookPage>(DataGridFrame);
                    break;

                default:
                    MessageBox.Show("Ви не можете додавати користувачів та вибрані ними книги!", "Помилка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }

            return;
        }

        if (action == "Статистика")
        {
            _pageNavigationService.NavigateTo<ShowStatisticsPage>(DataGridFrame);
            return;
        }

        _pageNavigationService.NavigateTo<ShowPage>(DataGridFrame, table, action);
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
