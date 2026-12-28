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

public partial class BookCatalogWindow : Window
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly IPageNavigationService _pageNavigationService;
    private readonly BookCatalogWindowViewModel _viewModel;

    public BookCatalogWindow(User user, BookCatalogWindowViewModel viewModel, IWindowNavigationService navigationService,
        IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _user = user;
        _viewModel = viewModel;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        _viewModel.LoadUser(user);
        DataContext = _viewModel;
        CreateBookCatalogPage();
    }

    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        CreateBookCatalogPage();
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
                break;

            case NavigationTarget.BookSearchWindow:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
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

    internal void RefreshBookCatalogPage()
    {
        CreateBookCatalogPage();
    }

    private void CreateBookCatalogPage()
    {
        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = _viewModel.SelectedSort.Value,
                GenreId = _viewModel.SelectedGenre.Value,
                Year = _viewModel.SelectedYear.Value,
                Language = _viewModel.SelectedLanguage.Value,
                AuthorId = _viewModel.SelectedAuthor.Value,
                PublisherId = _viewModel.SelectedPublisher.Value,
                Window = this,
                User = _user
            });
    }
}
