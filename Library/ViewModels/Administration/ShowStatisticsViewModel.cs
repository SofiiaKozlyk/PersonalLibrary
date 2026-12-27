using ClassLibrary.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;

namespace Library.ViewModels.Administration;

public partial class ShowStatisticsViewModel : ObservableObject
{
    private readonly IStatisticsRepository _statisticsRepository;

    [ObservableProperty]
    private ObservableCollection<string> topUsers = new();

    [ObservableProperty]
    private ObservableCollection<string> topBooks = new();

    public ShowStatisticsViewModel(IStatisticsRepository statisticsRepository)
    {
        _statisticsRepository = statisticsRepository;
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        var users = _statisticsRepository.GetTopUsers();
        var books = _statisticsRepository.GetTopBooks();

        TopUsers = new ObservableCollection<string>(users.Take(3).Select((user, index) =>
                $"{index + 1}. {user.FirstName.Trim()} {user.LastName.Trim()}"));

        TopBooks = new ObservableCollection<string>(books.Take(3).Select((book, index) =>
                $"{index + 1}. {book.Name.Trim()}"));
    }
}
