using ClassLibrary.Interfaces;
using ClassLibrary.Repositories;
using Library.Factories;
using Library.Services.Dialogs;
using Library.Services.Navigation;
using Library.ViewModels.Administration;
using Library.ViewModels.Authentication;
using Library.ViewModels.Authors;
using Library.ViewModels.Books;
using Library.ViewModels.Genres;
using Library.ViewModels.Publishers;
using Library.ViewModels.Users;
using Library.Views.Administration;
using Library.Views.Authentication;
using Library.Views.Authors;
using Library.Views.Books;
using Library.Views.Genres;
using Library.Views.Publishers;
using Library.Views.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IAuthorRepository, AuthorRepository>();
        services.AddTransient<IPublisherRepository, PublisherRepository>();
        services.AddTransient<IGenreRepository, GenreRepository>();
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<IBookRepository, BookRepository>();
        services.AddTransient<IUserBookRepository, UserBookRepository>();
        services.AddTransient<IStatisticsRepository, StatisticsRepository>();

        services.AddSingleton<IWindowNavigationService, WindowNavigationService>();
        services.AddSingleton<IPageNavigationService, PageNavigationService>();
        services.AddSingleton<IDialogService, DialogService>();

        services.AddTransient<MainWindow>();
        services.AddTransient<UserWindow>();
        services.AddTransient<BookCatalogWindow>();
        services.AddTransient<BookInfoWindow>();
        services.AddTransient<BookSearchWindow>();
        services.AddTransient<ShowWindow>();
        services.AddTransient<LoginWindow>();

        services.AddTransient<BookCatalogPage>();
        services.AddTransient<AddAuthorPage>();
        services.AddTransient<AddPublisherPage>();
        services.AddTransient<AddGenrePage>();
        services.AddTransient<AddBookPage>();
        services.AddTransient<ShowPage>();
        services.AddTransient<ShowStatisticsPage>();

        services.AddTransient<AddAuthorViewModel>();
        services.AddTransient<AddGenreViewModel>();
        services.AddTransient<AddPublisherViewModel>();
        services.AddTransient<AddBookViewModel>();
        services.AddTransient<ShowWindowViewModel>();
        services.AddTransient<ShowStatisticsViewModel>();
        services.AddTransient<RegistrationViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<UserWindowViewModel>();
        services.AddTransient<BookCatalogWindowViewModel>();
        services.AddTransient<BookSearchWindowViewModel>();
        services.AddTransient<BookInfoViewModel>();
        services.AddTransient<BookCatalogViewModel>();

        services.AddTransient<ShowViewModelFactory>();

        return services;
    }
}
