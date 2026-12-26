using Library.ViewModels.Genres;
using System.Windows.Controls;

namespace Library.Views.Genres;

public partial class AddGenrePage : Page
{
    public AddGenrePage(AddGenreViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
