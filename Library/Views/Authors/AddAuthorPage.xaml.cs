using Library.ViewModels.Authors;
using System.Windows.Controls;

namespace Library.Views.Authors;

public partial class AddAuthorPage : Page
{
    public AddAuthorPage(AddAuthorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
