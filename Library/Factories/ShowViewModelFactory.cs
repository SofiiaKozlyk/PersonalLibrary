using Library.Models.Enums;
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

    public ShowViewModel Create(AdminTable table, AdminAction action)
    {
        return ActivatorUtilities.CreateInstance<ShowViewModel>(_serviceProvider, table, action);
    }
}
