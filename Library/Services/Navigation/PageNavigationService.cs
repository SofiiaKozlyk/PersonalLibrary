using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Controls;

namespace Library.Services.Navigation;

public class PageNavigationService : IPageNavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public PageNavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TPage>(Frame frame, params object[] parameters) where TPage : Page
    {
        var page = ActivatorUtilities.CreateInstance<TPage>(_serviceProvider, parameters);
        frame.Content = page;
    }
}
