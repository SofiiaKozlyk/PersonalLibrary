using Library.ViewModels.Administration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Library.Factories;

public class ShowViewModelFactory
{
    private readonly IServiceProvider _serviceProvider;

    public ShowViewModelFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ShowViewModel Create(string table, string action)
    {
        return ActivatorUtilities.CreateInstance<ShowViewModel>(_serviceProvider, table, action);
    }
}
