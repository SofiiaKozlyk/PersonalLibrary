using Library.ViewModels.Administration;
using System.Windows.Controls;

namespace Library.Views.Administration;

public partial class ShowStatisticsPage : Page
{
    public ShowStatisticsPage(ShowStatisticsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
