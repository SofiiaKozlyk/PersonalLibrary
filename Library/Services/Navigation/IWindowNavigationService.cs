using System.Windows;

namespace Library.Services.Navigation;

public interface IWindowNavigationService
{
    void NavigateTo<TWindow>(Window currentWindow, params object[] parameters) where TWindow : Window;
    void NavigateToWithoutClosing<TWindow>(Window currentWindow, params object[] parameters) where TWindow : Window;
}
