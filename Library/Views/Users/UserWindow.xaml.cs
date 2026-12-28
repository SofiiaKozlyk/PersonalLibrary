using ClassLibrary.Entities;
using Library.Models;
using Library.Models.Enums;
using Library.Services.Navigation;
using Library.ViewModels.Users;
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

    public UserWindow(User user, UserWindowViewModel viewModel, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        viewModel.LoadUser(_user);
        DataContext = viewModel;

        BookStatusComboBox.SelectionChanged += BookStatusComboBox_SelectionChanged;
        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = "Усі",
                Language = "Усі",
                Window = this,
                User = _user
            });
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || DataContext is not UserWindowViewModel viewModel || viewModel.Navigation.SelectedWindow == null)
            return;

        switch (viewModel.Navigation.SelectedWindow.Value)
        {
            case NavigationTarget.UserWindow:
                break;

            case NavigationTarget.BookCatalogWindow:
                _navigationService.NavigateTo<BookCatalogWindow>(this, _user);
                break;

            case NavigationTarget.BookSearchWindow:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
                break;

            case NavigationTarget.AdminWindow:
                if (_user.Status.Trim() == "Admin")
                    _navigationService.NavigateTo<ShowWindow>(this, _user);
                break;

            case NavigationTarget.MainWindow:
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
}
