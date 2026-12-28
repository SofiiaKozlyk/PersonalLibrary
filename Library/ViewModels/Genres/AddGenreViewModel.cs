using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Services.Dialogs;
using System;
using System.Windows;

namespace Library.ViewModels.Genres;

public partial class AddGenreViewModel : ObservableObject
{
    private readonly IGenreRepository _genreRepository;
    private readonly IDialogService _dialogService;

    public AddGenreViewModel(IGenreRepository genreRepository, IDialogService dialogService)
    {
        _genreRepository = genreRepository;
        _dialogService = dialogService;
    }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [RelayCommand]
    private void AddGenre()
    {
        string normalizedName = Name.Trim();
        string normalizedDescription = Description.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName) ||
            string.IsNullOrWhiteSpace(normalizedDescription))
        {
            _dialogService.ShowError("Заповніть усі поля!");
            return;
        }

        if (_genreRepository.Exists(normalizedName))
        {
            _dialogService.ShowError("Такий жанр вже існує!");
            return;
        }

        var genre = new Genre
        {
            Name = normalizedName,
            Description = normalizedDescription
        };

        _genreRepository.Add(genre);
        _dialogService.ShowInformation("Жанр успішно додано!");
    }
}
