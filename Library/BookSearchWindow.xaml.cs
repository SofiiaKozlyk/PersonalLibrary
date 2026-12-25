using ClassLibrary.Entities;
using Library.Services;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class BookSearchWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;

    public BookSearchWindow(User user, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _user = user;
        _navigationService = navigationService;

        if (_user.Status.Trim() != "Admin")
        {
            ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
            windowSelectedItem.IsEnabled = false;
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        BookCatalogFrame.Content = new BookCatalogPage(SearchText.Text, null, null, "Усі", null, null, this, _user);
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
