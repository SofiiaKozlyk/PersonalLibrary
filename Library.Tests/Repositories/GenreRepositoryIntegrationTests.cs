using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class GenreRepositoryIntegrationTests
{
    [Fact]
    public void QueryUpdateAndDelete_ReflectPersistedGenreChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Genre.AddRange(
                new Genre("Детектив", "Загадки") { id_genre = 1 },
                new Genre("Фантастика", "Уявні світи") { id_genre = 2 });
        });
        var repository = new GenreRepository(database.ContextFactory);

        Assert.Equal(new[] { "Детектив", "Фантастика" }, repository.GetAllGenres().Select(genre => genre.Name));
        Assert.True(repository.Exists("Детектив"));
        Assert.False(repository.Exists("Невідомий"));
        Assert.Equal(2, repository.GetAll().Count);
        Assert.Null(repository.GetById(999));

        var genre = repository.GetById(1)!;
        genre.Description = "Оновлений опис";
        repository.Update(genre, nameof(Genre.Description));

        Assert.Equal("Оновлений опис", repository.GetById(1)!.Description);
        repository.Delete(genre);

        Assert.Null(repository.GetById(1));
        Assert.Single(repository.GetAllGenres());
    }
}
