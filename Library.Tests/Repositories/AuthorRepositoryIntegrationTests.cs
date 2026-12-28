using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class AuthorRepositoryIntegrationTests
{
    [Fact]
    public void QueryUpdateAndDelete_ReflectPersistedAuthorChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.AddRange(
                CreateAuthor(1, "Іван", "Франко"),
                CreateAuthor(2, "Тарас", "Шевченко"));
        });
        var repository = new AuthorRepository(database.ContextFactory);

        Assert.Equal(new[] { "Франко", "Шевченко" }, repository.GetAllAuthors().Select(author => author.LastName));
        Assert.True(repository.Exists("Іван", "Франко"));
        Assert.False(repository.Exists("Іван", "Невідомий"));
        Assert.Equal(2, repository.GetAll().Count);
        Assert.Null(repository.GetById(999));

        var author = repository.GetById(1)!;
        author.Country = "Україна";
        repository.Update(author, nameof(Author.Country));

        Assert.Equal("Україна", repository.GetById(1)!.Country);
        repository.Delete(author);

        Assert.Null(repository.GetById(1));
        Assert.Single(repository.GetAllAuthors());
    }

    private static Author CreateAuthor(int id, string firstName, string lastName) =>
        new(firstName, lastName, new DateTime(1980, 1, 1), "Україна")
        {
            id_author = id
        };
}
