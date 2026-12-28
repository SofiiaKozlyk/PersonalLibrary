using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Models;
using Library.Models.Enums;
using Library.Services.Dialogs;
using System;
using System.Collections.ObjectModel;

namespace Library.ViewModels.Administration;

public partial class ShowViewModel : ObservableObject
{
    private readonly AdminTable _table;
    private readonly AdminAction _action;

    private readonly IAuthorRepository _authorRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IDialogService _dialogService;

    public ShowViewModel(AdminTable table, AdminAction action, IAuthorRepository authorRepository, IPublisherRepository publisherRepository,
        IGenreRepository genreRepository, IUserRepository userRepository, IBookRepository bookRepository, IUserBookRepository userBookRepository,
        IDialogService dialogService)
    {
        _table = table;
        _action = action;

        _authorRepository = authorRepository;
        _publisherRepository = publisherRepository;
        _genreRepository = genreRepository;
        _userRepository = userRepository;
        _bookRepository = bookRepository;
        _userBookRepository = userBookRepository;
        _dialogService = dialogService;

        LoadItems();
    }

    [ObservableProperty]
    private ObservableCollection<object> items = new();

    [ObservableProperty]
    private object? selectedItem;

    public bool CanDelete => _action == AdminAction.Delete;
    public bool CanEdit => _action == AdminAction.Edit;
    public bool IsReadOnly => !CanEdit;

    private void LoadItems()
    {
        var records = _table switch
        {
            AdminTable.Author => _authorRepository.GetAll(),
            AdminTable.Publisher => _publisherRepository.GetAll(),
            AdminTable.Genre => _genreRepository.GetAll(),
            AdminTable.User => _userRepository.GetAll(),
            AdminTable.Book => _bookRepository.GetAll(),
            AdminTable.AddBook => _userBookRepository.GetAll(),
            _ => throw new ArgumentException("Невідома таблиця.")
        };

        Items = new ObservableCollection<object>(records);
    }

    [RelayCommand]
    private void DeleteSelected()
    {
        if (SelectedItem == null)
        {
            _dialogService.ShowError("Виберіть запис для видалення!");
            return;
        }

        if (!_dialogService.ShowConfirmation("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення"))
        {
            return;
        }

        switch (_table)
        {
            case AdminTable.Author:
                _authorRepository.Delete((Author)SelectedItem);
                break;

            case AdminTable.Publisher:
                _publisherRepository.Delete((Publisher)SelectedItem);
                break;

            case AdminTable.Genre:
                _genreRepository.Delete((Genre)SelectedItem);
                break;

            case AdminTable.User:
                _userRepository.Delete((User)SelectedItem);
                break;

            case AdminTable.Book:
                _bookRepository.Delete((Book)SelectedItem);
                break;

            case AdminTable.AddBook:
                _userBookRepository.Delete((AddBook)SelectedItem);
                break;

            default:
                throw new ArgumentException("Невідома таблиця.");
        }

        SelectedItem = null;
        LoadItems();
    }

    [RelayCommand]
    private void UpdateItem(CellEditInfo editInfo)
    {
        if (editInfo?.Entity == null || string.IsNullOrWhiteSpace(editInfo.PropertyName))
        {
            return;
        }

        try
        {
            switch (_table)
            {
                case AdminTable.Author:
                    _authorRepository.Update((Author)editInfo.Entity, editInfo.PropertyName);
                    break;

                case AdminTable.Publisher:
                    _publisherRepository.Update((Publisher)editInfo.Entity, editInfo.PropertyName);
                    break;

                case AdminTable.Genre:
                    _genreRepository.Update((Genre)editInfo.Entity, editInfo.PropertyName);
                    break;

                case AdminTable.User:
                    _userRepository.Update((User)editInfo.Entity, editInfo.PropertyName);
                    break;

                case AdminTable.Book:
                    _bookRepository.Update((Book)editInfo.Entity, editInfo.PropertyName);
                    break;

                case AdminTable.AddBook:
                    _userBookRepository.Update((AddBook)editInfo.Entity, editInfo.PropertyName);
                    break;

                default:
                    throw new ArgumentException("Невідома таблиця.");
            }

            LoadItems();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Не вдалося зберегти зміни: {ex.Message}");
            LoadItems();
        }
    }
}
