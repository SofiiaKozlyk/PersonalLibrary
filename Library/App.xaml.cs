using ClassLibrary;
using Library.Infrastructure;
using Library.Views.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Library;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private ServiceProvider _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddApplicationServices();

        var connectionString = @"Server=localhost\SQLEXPRESS;Database=libraryCW;
                                Trusted_Connection=True;TrustServerCertificate=true;";
        services.AddDbContextFactory<ApplicationContext>(options =>
                    options.UseSqlServer(connectionString));

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
