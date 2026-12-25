using ClassLibrary.Entities;
using Library.Services;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class UserWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;

    public UserWindow(User user, IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _user = user;
        _navigationService = navigationService;

        BookStatusComboBox.SelectionChanged += BookStatusComboBox_SelectionChanged;
        if(_user != null)
        {
            LoadUserInfo();
            BookCatalogFrame.Content = new BookCatalogPage("Усі", null, null, "Усі", null, null, this, _user);
            if (_user.Status.Trim() != "Admin")
            {
                ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
                windowSelectedItem.IsEnabled = false;
            }
        }
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (WindowComboBox.SelectedIndex)
        {
            case 1:
                _navigationService.NavigateTo<BookCatalogWindow>(this, _user);
                break;

            case 2:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
                break;

            case 3:
                _navigationService.NavigateTo<ShowWindow>(this, _user);
                break;

            case 4:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
        }
    }

    private void BookStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ComboBoxItem bookStatusSelectedItem = (ComboBoxItem)BookStatusComboBox.Items[BookStatusComboBox.SelectedIndex];
        BookCatalogFrame.Content = new BookCatalogPage($"{bookStatusSelectedItem.Content}", null, null, "Усі", null, null, this, _user);
    }

    private void LoadUserInfo()
    {
        UserLoginLabel.Content = $"{_user.Login}";
        UserFirstNameLabel.Content = $"{_user.FirstName}";
        UserLastNameLabel.Content = $"{_user.LastName}";
        UserBirthdayLabel.Content = $"{_user.Birthday}";
        UserRegistrationDateLabel.Content = $"{_user.RegistrationDate}";
    }
}
