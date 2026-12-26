using ClassLibrary.Entities;
using Library.Services;
using Library.Views.Administration;
using Library.Views.Authentication;
using Library.Views.Users;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Books;

public partial class BookSearchWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly IPageNavigationService _pageNavigationService;

    public BookSearchWindow(User user, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        if (_user.Status.Trim() != "Admin")
        {
            ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
            windowSelectedItem.IsEnabled = false;
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = SearchText.Text,
                Language = "Усі",
                Window = this,
                User = _user
            });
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

            case 3:
                _navigationService.NavigateTo<ShowWindow>(this, _user);
                break;

            case 4:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
        }
    }
}
