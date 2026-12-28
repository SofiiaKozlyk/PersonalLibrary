using System.Windows.Controls;

namespace Library.Services.Navigation;

public interface IPageNavigationService
{
    void NavigateTo<TPage>(Frame frame, params object[] parameters) where TPage : Page;
}
