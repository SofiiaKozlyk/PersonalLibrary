using ClassLibrary.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models.Enums;
using Library.ViewModels.Shared;
using System;

namespace Library.ViewModels.Books;

public partial class BookSearchWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool canOpenAdmin;

    public WindowNavigationViewModel Navigation { get; }

    public event Action<string>? SearchRequested;

    public BookSearchWindowViewModel()
    {
        Navigation = new WindowNavigationViewModel(NavigationTarget.BookSearchWindow);
    }

    public void LoadUser(User user)
    {
        CanOpenAdmin = user.Status.Trim() == "Admin";
    }

    [RelayCommand]
    private void Search()
    {
        SearchRequested?.Invoke(SearchText);
    }
}
