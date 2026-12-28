using Library.ViewModels.Publishers;
using System.Windows.Controls;

namespace Library.Views.Publishers;

public partial class AddPublisherPage : Page
{
    public AddPublisherPage(AddPublisherViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
