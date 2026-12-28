using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class UserRepositoryIntegrationTests
{
    [Fact]
    public void LookupExistsUpdateAndDelete_ReflectPersistedUserChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.User.AddRange(
                CreateUser(1, "reader1", "one@example.com"),
                CreateUser(2, "reader2", "two@example.com"));
        });
        var repository = new UserRepository(database.ContextFactory);

        Assert.True(repository.ExistsByLoginOrEmail("reader1", "missing@example.com"));
        Assert.True(repository.ExistsByLoginOrEmail("missing", "two@example.com"));
        Assert.False(repository.ExistsByLoginOrEmail("missing", "missing@example.com"));
        Assert.Equal(2, repository.GetAll().Count);

        var user = repository.GetByLogin("reader1")!;
        Assert.Null(repository.GetByLogin("unknown"));
        user.Email = "updated@example.com";
        repository.Update(user, nameof(User.Email));

        Assert.Equal("updated@example.com", repository.GetByLogin("reader1")!.Email);
        Assert.True(repository.ExistsByLoginOrEmail("other", "updated@example.com"));

        repository.Delete(user);

        Assert.Null(repository.GetByLogin("reader1"));
        Assert.Single(repository.GetAll());
    }

    private static User CreateUser(int id, string login, string email) =>
        new(login, "password-hash", "Читач", "Користувач", email,
            new DateTime(1990, 1, 1), new DateTime(2020, 1, 1), "User")
        {
            id_user = id
        };
}
