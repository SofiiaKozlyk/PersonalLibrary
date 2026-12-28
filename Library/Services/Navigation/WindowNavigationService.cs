using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;

namespace Library.Services.Navigation;

public class WindowNavigationService : IWindowNavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public WindowNavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TWindow>(Window currentWindow, params object[] parameters) where TWindow : Window
    {
        var newWindow = ActivatorUtilities.CreateInstance<TWindow>(_serviceProvider, parameters);
        newWindow.Show();
        currentWindow.Close();
    }

    public void NavigateToWithoutClosing<TWindow>(Window currentWindow, params object[] parameters) where TWindow : Window
    {
        var newWindow = ActivatorUtilities.CreateInstance<TWindow>(_serviceProvider, parameters);
        newWindow.Show();
        currentWindow.Hide();
    }
}
