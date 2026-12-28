using ClassLibrary.Entities;
using Library.Models.Enums;
using Library.Services.Navigation;
using Library.ViewModels.Administration;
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
    private ShowWindowViewModel ViewModel => (ShowWindowViewModel)DataContext;

    public ShowWindow(User user, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService,
        ShowWindowViewModel viewModel)
    {
        InitializeComponent();

        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;
        DataContext = viewModel;

        _pageNavigationService.NavigateTo<ShowPage>(DataGridFrame, AdminTable.Author, AdminAction.View);
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ViewModel.Navigation.SelectedWindow == null)
            return;

        switch (ViewModel.Navigation.SelectedWindow.Value)
        {
            case NavigationTarget.UserWindow:
                _navigationService.NavigateTo<UserWindow>(this, _user);
                break;

            case NavigationTarget.BookCatalogWindow:
                _navigationService.NavigateTo<BookCatalogWindow>(this, _user);
                break;

            case NavigationTarget.BookSearchWindow:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
                break;

            case NavigationTarget.AdminWindow:
                break;

            case NavigationTarget.MainWindow:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
        }
    }

    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        var table = ViewModel.SelectedTable?.Value;
        var action = ViewModel.SelectedAction?.Value;

        if (ViewModel.SelectedTable == null || ViewModel.SelectedAction == null)
        {
            MessageBox.Show("Виберіть таблицю та дію!");
            return;
        }

        if (action == AdminAction.Add)
        {
            switch (table)
            {
                case AdminTable.Author:
                    _pageNavigationService.NavigateTo<AddAuthorPage>(DataGridFrame);
                    break;

                case AdminTable.Publisher:
                    _pageNavigationService.NavigateTo<AddPublisherPage>(DataGridFrame);
                    break;

                case AdminTable.Genre:
                    _pageNavigationService.NavigateTo<AddGenrePage>(DataGridFrame);
                    break;

                case AdminTable.Book:
                    _pageNavigationService.NavigateTo<AddBookPage>(DataGridFrame);
                    break;

                default:
                    MessageBox.Show("Ви не можете додавати користувачів та вибрані ними книги!", "Помилка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }

            return;
        }

        if (action == AdminAction.Statistics)
        {
            _pageNavigationService.NavigateTo<ShowStatisticsPage>(DataGridFrame);
            return;
        }

        _pageNavigationService.NavigateTo<ShowPage>(DataGridFrame, table.Value, action.Value);
    }
}
