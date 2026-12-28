using ClassLibrary.Entities;
using Library.Models;
using Library.Models.Enums;
using Library.Services.Navigation;
using Library.ViewModels.Books;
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
    private readonly BookSearchWindowViewModel _viewModel;

    public BookSearchWindow(User user, BookSearchWindowViewModel viewModel, IWindowNavigationService navigationService,
        IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _user = user;
        _viewModel = viewModel;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        _viewModel.LoadUser(_user);
        _viewModel.SearchRequested += OnSearchRequested;
        DataContext = _viewModel;
    }

    internal void RefreshSearchResults()
    {
        OnSearchRequested(_viewModel.SearchText);
    }

    private void OnSearchRequested(string searchText)
    {
        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = searchText,
                Language = "Усі",
                Window = this,
                User = _user
            });
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || _viewModel.Navigation.SelectedWindow == null)
            return;

        switch (_viewModel.Navigation.SelectedWindow.Value)
        {
            case NavigationTarget.UserWindow:
                _navigationService.NavigateTo<UserWindow>(this, _user);
                break;

            case NavigationTarget.BookCatalogWindow:
                _navigationService.NavigateTo<BookCatalogWindow>(this, _user);
                break;

            case NavigationTarget.BookSearchWindow:
                break;

            case NavigationTarget.AdminWindow:
                if (_viewModel.CanOpenAdmin)
                    _navigationService.NavigateTo<ShowWindow>(this, _user);
                break;

            case NavigationTarget.MainWindow:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
        }
    }
}
