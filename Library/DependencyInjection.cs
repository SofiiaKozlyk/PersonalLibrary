using ClassLibrary.Interfaces;
using ClassLibrary.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Library;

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

        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();
        services.AddTransient<AddAuthorPage>();
        services.AddTransient<AddGenrePage>();

        return services;
    }
}
