using ClassLibrary.Interfaces;
using ClassLibrary.Repositories;
using Library.Services;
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

        services.AddSingleton<IWindowNavigationService, WindowNavigationService>();

        services.AddTransient<MainWindow>();
        services.AddTransient<UserWindow>();
        services.AddTransient<BookCatalogWindow>();
        services.AddTransient<BookSearchWindow>();
        services.AddTransient<ShowWindow>();
        services.AddTransient<LoginWindow>();

        return services;
    }
}
