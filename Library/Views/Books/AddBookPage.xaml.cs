using Library.ViewModels.Books;
using System.Windows.Controls;

namespace Library.Views.Books;

public partial class AddBookPage : Page
{
    public AddBookPage(AddBookViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
