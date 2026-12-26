using ClassLibrary.Entities;
using Library.Services;
using Library.Views.Administration;
using Library.Views.Authentication;
using Library.Views.Books;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Users;

public partial class UserWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly IPageNavigationService _pageNavigationService;

    public UserWindow(User user, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        BookStatusComboBox.SelectionChanged += BookStatusComboBox_SelectionChanged;
        if (_user != null)
        {
            LoadUserInfo();
            _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame, 
                new BookCatalogPageParameters
                {
                    SortItem = "Усі",
                    Language = "Усі",
                    Window = this,
                    User = _user
                });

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
        if (BookStatusComboBox.SelectedItem is not ComboBoxItem selectedItem)
            return;

        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = selectedItem.Content.ToString(),
                Language = "Усі",
                Window = this,
                User = _user
            });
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
