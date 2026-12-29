using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Xunit;

namespace Library.Tests.Repositories;

public class BookRepositoryIntegrationTests
{
    [Fact]
    public void SearchBooks_MatchesBookTextAuthorAndGenre()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.AddRange(
                new Author("Тарас", "Шевченко", new DateTime(1814, 3, 9), "Україна") { id_author = 1 },
                new Author("Іван", "Франко", new DateTime(1856, 8, 27), "Україна") { id_author = 2 });
            db.Genre.AddRange(
                new Genre("Фантастика", "Опис") { id_genre = 1 },
                new Genre("Детектив", "Опис") { id_genre = 2 });
            db.Publisher.Add(new Publisher("Видавництво", "books@example.com", "Україна") { id_publisher = 1 });
            db.Book.AddRange(
                CreateBook(1, "Місяць", "Подорож", "Українська", 2020, 1, 1, 1),
                CreateBook(2, "Інша книга", "Місяць у тексті", "Українська", 2021, 1, 1, 1),
                CreateBook(3, "Старі справи", "Архів", "Українська", 2022, 2, 1, 2),
                CreateBook(4, "Без збігів", "Інший текст", "Англійська", 2023, 1, 1, 1));
        });
        var repository = new BookRepository(database.ContextFactory);

        var titleOrDescriptionMatches = repository.SearchBooks("Міся");
        var authorMatch = repository.SearchBooks("Франко");
        var genreMatch = repository.SearchBooks("Детектив");

        Assert.Equal(new[] { 1, 2 }, titleOrDescriptionMatches.Select(book => book.id_book).Order());
        Assert.Equal(new[] { 3 }, authorMatch.Select(book => book.id_book));
        Assert.Equal(new[] { 3 }, genreMatch.Select(book => book.id_book));
    }

    [Fact]
    public void GetFilteredBooks_AppliesFiltersAndBothSortDirections()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.AddRange(
                new Author("Автор", "Перший", new DateTime(1980, 1, 1), "Україна") { id_author = 1 },
                new Author("Автор", "Другий", new DateTime(1980, 1, 1), "Україна") { id_author = 2 });
            db.Genre.AddRange(
                new Genre("Жанр перший", "Опис") { id_genre = 1 },
                new Genre("Жанр другий", "Опис") { id_genre = 2 });
            db.Publisher.AddRange(
                new Publisher("Перше", "first@example.com", "Україна") { id_publisher = 1 },
                new Publisher("Друге", "second@example.com", "Україна") { id_publisher = 2 });
            db.Book.AddRange(
                CreateBook(10, "Alpha", "Опис", "English", 2024, 1, 1, 1),
                CreateBook(11, "Beta", "Опис", "English", 2024, 1, 1, 1),
                CreateBook(12, "Gamma", "Опис", "English", 2024, 1, 2, 1),
                CreateBook(13, "Delta", "Опис", "Українська", 2024, 1, 1, 1),
                CreateBook(14, "Epsilon", "Опис", "English", 2023, 1, 1, 1),
                CreateBook(15, "Zeta", "Опис", "English", 2024, 2, 1, 2));
        });
        var repository = new BookRepository(database.ContextFactory);

        var ascending = repository.GetFilteredBooks(1, 2024, "English", 1, 1, "Від А до Я");
        var descending = repository.GetFilteredBooks(1, 2024, "English", 1, 1, "Від Я до А");

        Assert.Equal(new[] { "Alpha", "Beta" }, ascending.Select(book => book.Name));
        Assert.Equal(new[] { "Beta", "Alpha" }, descending.Select(book => book.Name));
    }

    [Fact]
    public void GetMyBooks_FiltersByUserAndStatusAndSupportsAllStatuses()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.Add(new Author("Автор", "Тест", new DateTime(1980, 1, 1), "Україна") { id_author = 1 });
            db.Genre.Add(new Genre("Тестовий жанр", "Опис") { id_genre = 1 });
            db.Publisher.Add(new Publisher("Тестове", "test@example.com", "Україна") { id_publisher = 1 });
            db.Book.AddRange(
                CreateBook(20, "Reading", "Опис", "Українська", 2020, 1, 1, 1),
                CreateBook(21, "Read", "Опис", "Українська", 2021, 1, 1, 1),
                CreateBook(22, "Other user", "Опис", "Українська", 2022, 1, 1, 1));
            db.AddBook.AddRange(
                new AddBook(20, 7, "Читаю"),
                new AddBook(21, 7, "Прочитане"),
                new AddBook(22, 8, "Читаю"));
        });
        var repository = new BookRepository(database.ContextFactory);

        var reading = repository.GetMyBooks(7, "Читаю");
        var all = repository.GetMyBooks(7, "Усі");

        Assert.Equal(new[] { 20 }, reading.Select(book => book.id_book));
        Assert.Equal(new[] { 20, 21 }, all.Select(book => book.id_book).Order());
    }

    [Fact]
    public void GetAvailableValues_ReturnsDistinctOrderedYearsAndLanguages()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.Add(new Author("Автор", "Тест", new DateTime(1980, 1, 1), "Україна") { id_author = 1 });
            db.Genre.Add(new Genre("Тестовий жанр", "Опис") { id_genre = 1 });
            db.Publisher.Add(new Publisher("Тестове", "test@example.com", "Україна") { id_publisher = 1 });
            db.Book.AddRange(
                CreateBook(30, "Book A", "Опис", "Українська", 2022, 1, 1, 1),
                CreateBook(31, "Book B", "Опис", "English", 2020, 1, 1, 1),
                CreateBook(32, "Book C", "Опис", "Українська", 2022, 1, 1, 1));
        });
        var repository = new BookRepository(database.ContextFactory);

        Assert.Equal(new[] { 2020, 2022 }, repository.GetAvailablePublicationYears());
        Assert.Equal(new[] { "English", "Українська" }, repository.GetAvailableLanguages());
    }

    [Fact]
    public void GetByIdExistsUpdateAndDelete_ReflectPersistedBookChanges()
    {
        using var database = new SqliteRepositoryDatabase();
        database.Seed(db =>
        {
            db.Author.Add(new Author("Автор", "Тест", new DateTime(1980, 1, 1), "Україна") { id_author = 1 });
            db.Genre.Add(new Genre("Тестовий жанр", "Опис") { id_genre = 1 });
            db.Publisher.Add(new Publisher("Тестове", "test@example.com", "Україна") { id_publisher = 1 });
            db.Book.Add(CreateBook(40, "Original", "Опис", "Українська", 2020, 1, 1, 1));
        });
        var repository = new BookRepository(database.ContextFactory);
        var book = repository.GetById(40)!;

        Assert.True(repository.ExistsByName("Original"));
        Assert.Null(repository.GetById(999));

        book.Name = "Updated";
        repository.Update(book, nameof(Book.Name));

        Assert.Equal("Updated", repository.GetById(40)!.Name);
        Assert.True(repository.ExistsByName("Updated"));
        Assert.False(repository.ExistsByName("Original"));

        repository.Delete(book);

        Assert.Null(repository.GetById(40));
    }

    private static Book CreateBook(
        int id,
        string name,
        string description,
        string language,
        int year,
        int genreId,
        int publisherId,
        int authorId) =>
        new("unused.png", name, description, language, year, genreId, publisherId, authorId)
        {
            id_book = id
        };
}
