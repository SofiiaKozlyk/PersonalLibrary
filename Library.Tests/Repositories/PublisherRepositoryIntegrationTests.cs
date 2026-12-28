using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class PublisherRepositoryIntegrationTests
{
    [Fact]
    public void QueryUpdateAndDelete_ReflectPersistedPublisherChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Publisher.AddRange(
                new Publisher("Бета", "beta@example.com", "Україна") { id_publisher = 1 },
                new Publisher("Альфа", "alpha@example.com", "Україна") { id_publisher = 2 });
        });
        var repository = new PublisherRepository(database.ContextFactory);

        Assert.Equal(new[] { "Альфа", "Бета" }, repository.GetAllPublishers().Select(publisher => publisher.Name));
        Assert.True(repository.ExistsByNameOrEmail("Бета", "missing@example.com"));
        Assert.True(repository.ExistsByNameOrEmail("missing", "alpha@example.com"));
        Assert.False(repository.ExistsByNameOrEmail("missing", "missing@example.com"));
        Assert.Equal(2, repository.GetAll().Count);
        Assert.Null(repository.GetById(999));

        var publisher = repository.GetById(1)!;
        publisher.Country = "Польща";
        repository.Update(publisher, nameof(Publisher.Country));

        Assert.Equal("Польща", repository.GetById(1)!.Country);
        repository.Delete(publisher);

        Assert.Null(repository.GetById(1));
        Assert.Single(repository.GetAllPublishers());
    }
}
