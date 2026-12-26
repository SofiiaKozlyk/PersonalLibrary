using ClassLibrary.Entities;
using ClassLibrary.Helpers.Validators;
using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.Services.Dialogs;

namespace Library.ViewModels.Publishers;

public partial class AddPublisherViewModel : ObservableObject
{
    private readonly IPublisherRepository _publisherRepository;
    private readonly IDialogService _dialogService;

    public AddPublisherViewModel(IPublisherRepository publisherRepository, IDialogService dialogService)
    {
        _publisherRepository = publisherRepository;
        _dialogService = dialogService;
    }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string country = string.Empty;

    [RelayCommand]
    private void AddPublisher()
    {
        string normalizedName = Name.Trim();
        string normalizedEmail = Email.Trim();
        string normalizedCountry = Country.Trim();

        string? validationError = PublisherValidator.Validate(normalizedName, normalizedEmail, normalizedCountry);
        if (validationError != null)
        {
            _dialogService.ShowError(validationError);
            return;
        }

        if (_publisherRepository.ExistsByNameOrEmail(normalizedName, normalizedEmail))
        {
            _dialogService.ShowError("Таке видавництво вже існує!");
            return;
        }

        var publisher = new Publisher
        {
            Name = normalizedName,
            Email = normalizedEmail,
            Country = normalizedCountry
        };

        _publisherRepository.Add(publisher);
        _dialogService.ShowInformation("Видавництво успішно додано!");
    }
}
