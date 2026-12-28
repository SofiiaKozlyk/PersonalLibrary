using ClassLibrary.Entities;
using Library.Models;
using Library.Services.Navigation;
using Library.ViewModels.Books;
using Library.Views.Users;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Books;

public partial class BookCatalogPage : Page
{
    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly BookCatalogViewModel _viewModel;

    public BookCatalogPage(BookCatalogPageParameters parameters, BookCatalogViewModel viewModel, 
        IWindowNavigationService navigationService)
    {
        InitializeComponent();
        _user = parameters.User;
        _navigationService = navigationService;

        _viewModel = viewModel;
        _viewModel.ViewBookRequested += OnViewBookRequested;
        DataContext = _viewModel;

        if (parameters.Window is UserWindow)
        {
            _viewModel.LoadMyBooks(_user.id_user, parameters.SortItem);
        }
        else if (parameters.Window is BookCatalogWindow)
        {
            _viewModel.LoadCatalog(parameters);
        }
        else if (parameters.Window is BookSearchWindow)
        {
            _viewModel.LoadSearchResults(parameters.SortItem);
        }
    }

    private void OnViewBookRequested(Book book)
    {
        Window parentWindow = Window.GetWindow(this);
        _navigationService.NavigateToWithoutClosing<BookInfoWindow>(parentWindow, book, parentWindow, _user);
    }
}
