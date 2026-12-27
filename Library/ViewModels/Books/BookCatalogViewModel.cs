using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Library.ViewModels.Books;

public partial class BookCatalogViewModel : ObservableObject
{
    private readonly IBookRepository _bookRepository;

    public ObservableCollection<BookCatalogItem> Books { get; } = new();

    public event Action<Book>? ViewBookRequested;

    public BookCatalogViewModel(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public void LoadSearchResults(string search)
    {
        var books = _bookRepository.SearchBooks(search);
        LoadBooks(books);
    }

    public void LoadMyBooks(int userId, string status)
    {
        var books = _bookRepository.GetMyBooks(userId, status);
        LoadBooks(books);
    }

    public void LoadCatalog(BookCatalogPageParameters parameters)
    {
        var books = _bookRepository.GetFilteredBooks(
            parameters.GenreId,
            parameters.Year,
            parameters.Language,
            parameters.AuthorId,
            parameters.PublisherId,
            parameters.SortItem);

        LoadBooks(books);
    }

    private void LoadBooks(List<Book> books)
    {
        Books.Clear();
        foreach (var book in books)
            Books.Add(new BookCatalogItem(book));
    }

    [RelayCommand]
    private void ViewBook(BookCatalogItem? item)
    {
        if (item == null)
            return;

        ViewBookRequested?.Invoke(item.Book);
    }
}
