using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class UserBookRepositoryIntegrationTests
{
    [Fact]
    public void AddGetStatusUpdateAndDelete_PersistUserBookChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.Add(new Author("Автор", "Тест", new DateTime(1980, 1, 1), "Україна") { id_author = 1 });
            db.Genre.Add(new Genre("Тестовий жанр", "Опис") { id_genre = 1 });
            db.Publisher.Add(new Publisher("Тестове", "test@example.com", "Україна") { id_publisher = 1 });
            db.Book.Add(new Book("unused.png", "Книга", "Опис", "Українська", 2024, 1, 1, 1)
            {
                id_book = 20
            });
            db.User.Add(CreateUser(10, "reader"));
        });
        var repository = new UserBookRepository(database.ContextFactory);

        repository.Add(10, 20, "Читаю   ");

        Assert.True(repository.IsBookAdded(10, 20));
        Assert.Equal("Читаю", repository.GetBookStatus(10, 20));

        repository.UpdateStatus(10, 20, "Прочитане");

        Assert.Equal("Прочитане", repository.GetBookStatus(10, 20));
        repository.Delete(new AddBook(20, 10, "Прочитане"));

        Assert.False(repository.IsBookAdded(10, 20));
        Assert.Null(repository.GetBookStatus(10, 20));
    }

    [Fact]
    public void UpdateStatus_WhenUserBookDoesNotExist_DoesNotInsertRecord()
    {
        using var database = new SqliteRepositoryDatabase();
        var repository = new UserBookRepository(database.ContextFactory);

        repository.UpdateStatus(10, 20, "Читаю");

        Assert.False(repository.IsBookAdded(10, 20));
        Assert.Null(repository.GetBookStatus(10, 20));
    }

    private static User CreateUser(int id, string login) =>
        new(login, "password-hash", "Читач", "Користувач", $"{login}@example.com",
            new DateTime(1990, 1, 1), new DateTime(2020, 1, 1), "User")
        {
            id_user = id
        };
}
