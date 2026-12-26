using ClassLibrary.Interfaces;
using System.Windows.Controls;

namespace Library.Views.Administration;

public partial class ShowStatisticsPage : Page
{
    private readonly IStatisticsRepository _statisticsRepository;

    public ShowStatisticsPage(IStatisticsRepository statisticsRepository)
    {
        InitializeComponent();
        _statisticsRepository = statisticsRepository;
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        var topUsers = _statisticsRepository.GetTopUsers();
        var topBooks = _statisticsRepository.GetTopBooks();

        if (topUsers.Count > 0)
            TopUser1Label.Content = $"{topUsers[0].FirstName.Trim()} {topUsers[0].LastName.Trim()}";

        if (topUsers.Count > 1)
            TopUser2Label.Content = $"{topUsers[1].FirstName.Trim()} {topUsers[1].LastName.Trim()}";

        if (topUsers.Count > 2)
            TopUser3Label.Content = $"{topUsers[2].FirstName.Trim()} {topUsers[2].LastName.Trim()}";

        if (topBooks.Count > 0)
            TopBook1Label.Content = topBooks[0].Name.Trim();

        if (topBooks.Count > 1)
            TopBook2Label.Content = topBooks[1].Name.Trim();

        if (topBooks.Count > 2)
            TopBook3Label.Content = topBooks[2].Name.Trim();
    }
}
