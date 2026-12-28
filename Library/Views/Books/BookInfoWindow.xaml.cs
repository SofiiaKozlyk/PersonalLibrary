using ClassLibrary.Entities;
using Library.Models;
using Library.Services.Navigation;
using Library.ViewModels.Books;
using Library.Views.Users;
using System.Windows;
using System.Windows.Controls;

namespace Library.Views.Books;

public partial class BookInfoWindow : Window
{
    private readonly Window _parentWindow;
    private readonly User _user;
    private readonly BookInfoViewModel _viewModel;
    private readonly IPageNavigationService _pageNavigationService;

    public BookInfoWindow(Book book, Window window, User user, BookInfoViewModel viewModel, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        _parentWindow = window;
        _user = user;
        _pageNavigationService = pageNavigationService;

        _viewModel = viewModel;
        _viewModel.LoadBookInfo(book, user);
        DataContext = _viewModel;
    }

    private void ReturnButton_Click(object sender, RoutedEventArgs e)
    {
        if (_parentWindow is UserWindow userWindow)
            ReturnToUserWindow(userWindow);
        else if (_parentWindow is BookCatalogWindow catalogWindow)
            ReturnToCatalogWindow(catalogWindow);
        else if (_parentWindow is BookSearchWindow searchWindow)
            ReturnToSearchWindow(searchWindow);
    }

    private void ReturnToUserWindow(UserWindow userWindow)
    {
        var selectedItem = userWindow.BookStatusComboBox.SelectedItem as ComboBoxItem;
        if (selectedItem == null)
            return;

        _pageNavigationService.NavigateTo<BookCatalogPage>(userWindow.BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = selectedItem.Content.ToString(),
                Language = "Усі",
                Window = userWindow,
                User = _user
            });

        userWindow.Show();
        Close();
    }

    private void ReturnToCatalogWindow(BookCatalogWindow catalogWindow)
    {
        catalogWindow.RefreshBookCatalogPage();
        catalogWindow.Show();
        Close();
    }

    private void ReturnToSearchWindow(BookSearchWindow searchWindow)
    {
        searchWindow.RefreshSearchResults();
        searchWindow.Show();
        Close();
    }
}
