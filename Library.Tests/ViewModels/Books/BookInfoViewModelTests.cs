using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.ViewModels.Books;
using Moq;
using Xunit;

namespace Library.Tests.ViewModels.Books;

public class BookInfoViewModelTests
{
    [Fact]
    public void LoadBookInfo_PopulatesBookDetailsAndEnablesAddingWhenNotAlreadyAdded()
    {
        var authorRepository = new Mock<IAuthorRepository>();
        var genreRepository = new Mock<IGenreRepository>();
        var publisherRepository = new Mock<IPublisherRepository>();
        var userBookRepository = new Mock<IUserBookRepository>();
        var author = new Author("  Тарас  ", "  Шевченко  ", new DateTime(1814, 3, 9), "Україна");
        var genre = new Genre("Детектив", "Опис");
        var publisher = new Publisher("Видавництво", "info@example.com", "Україна");
        var book = CreateBook();
        var user = CreateUser();

        authorRepository.Setup(x => x.GetById(book.id_author)).Returns(author);
        genreRepository.Setup(x => x.GetById(book.id_genre)).Returns(genre);
        publisherRepository.Setup(x => x.GetById(book.id_publisher)).Returns(publisher);
        userBookRepository.Setup(x => x.GetBookStatus(user.id_user, book.id_book)).Returns((string?)null);
        var viewModel = CreateViewModel(authorRepository, genreRepository, publisherRepository, userBookRepository);

        viewModel.LoadBookInfo(book, user);

        Assert.Equal(book.Name, viewModel.Name);
        Assert.Equal(book.Description, viewModel.Description);
        Assert.Equal("2024", viewModel.PublicationYear);
        Assert.Equal(book.Language, viewModel.Language);
        Assert.Equal("Тарас Шевченко", viewModel.Author);
        Assert.Equal("Детектив", viewModel.Genre);
        Assert.Equal("Видавництво", viewModel.Publisher);
        Assert.NotNull(viewModel.BookImage);
        Assert.Equal(viewModel.Statuses[0], viewModel.SelectedStatus);
        Assert.True(viewModel.CanAddBook);

        authorRepository.Verify(x => x.GetById(book.id_author), Times.Once);
        genreRepository.Verify(x => x.GetById(book.id_genre), Times.Once);
        publisherRepository.Verify(x => x.GetById(book.id_publisher), Times.Once);
        userBookRepository.Verify(x => x.GetBookStatus(user.id_user, book.id_book), Times.Once);
    }

    [Fact]
    public void LoadBookInfo_UsesFallbacksAndExistingStatusWhenLookupsAreMissing()
    {
        var authorRepository = new Mock<IAuthorRepository>();
        var genreRepository = new Mock<IGenreRepository>();
        var publisherRepository = new Mock<IPublisherRepository>();
        var userBookRepository = new Mock<IUserBookRepository>();
        var book = CreateBook();
        var user = CreateUser();

        authorRepository.Setup(x => x.GetById(book.id_author)).Returns((Author?)null);
        genreRepository.Setup(x => x.GetById(book.id_genre)).Returns((Genre?)null);
        publisherRepository.Setup(x => x.GetById(book.id_publisher)).Returns((Publisher?)null);
        userBookRepository.Setup(x => x.GetBookStatus(user.id_user, book.id_book)).Returns("Читаю");
        var viewModel = CreateViewModel(authorRepository, genreRepository, publisherRepository, userBookRepository);

        viewModel.LoadBookInfo(book, user);

        Assert.Equal("Невідомий автор", viewModel.Author);
        Assert.Equal("Невідомий жанр", viewModel.Genre);
        Assert.Equal("Невідоме видавництво", viewModel.Publisher);
        Assert.Equal("Читаю", viewModel.SelectedStatus);
        Assert.False(viewModel.CanAddBook);
    }

    [Fact]
    public void AddBookCommand_AddsOnceAndChangingStatusUpdatesRepository()
    {
        var userBookRepository = new Mock<IUserBookRepository>();
        var book = CreateBook();
        var user = CreateUser();
        var viewModel = CreateViewModel(userBookRepository: userBookRepository);
        viewModel.LoadBookInfo(book, user);

        viewModel.SelectedStatus = "Улюблене";
        viewModel.AddBookCommand.Execute(null);
        viewModel.AddBookCommand.Execute(null);
        viewModel.SelectedStatus = "Читаю";

        userBookRepository.Verify(
            x => x.Add(user.id_user, book.id_book, "Улюблене"),
            Times.Once);
        userBookRepository.Verify(
            x => x.UpdateStatus(user.id_user, book.id_book, "Читаю"),
            Times.Once);
        Assert.False(viewModel.CanAddBook);
    }

    [Fact]
    public void ChangingStatusForAlreadyAddedBook_UpdatesStatusWithoutAddingAgain()
    {
        var userBookRepository = new Mock<IUserBookRepository>();
        var book = CreateBook();
        var user = CreateUser();
        userBookRepository.Setup(x => x.GetBookStatus(user.id_user, book.id_book)).Returns("Читаю");
        var viewModel = CreateViewModel(userBookRepository: userBookRepository);
        viewModel.LoadBookInfo(book, user);

        viewModel.SelectedStatus = "Прочитане";
        viewModel.AddBookCommand.Execute(null);

        userBookRepository.Verify(
            x => x.UpdateStatus(user.id_user, book.id_book, "Прочитане"),
            Times.Once);
        userBookRepository.Verify(
            x => x.Add(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
        Assert.False(viewModel.CanAddBook);
    }

    [Fact]
    public void AddBookCommand_WhenBookInfoHasNotBeenLoaded_DoesNotAddBook()
    {
        var userBookRepository = new Mock<IUserBookRepository>();
        var viewModel = CreateViewModel(userBookRepository: userBookRepository);

        viewModel.AddBookCommand.Execute(null);

        userBookRepository.Verify(
            x => x.Add(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    private static BookInfoViewModel CreateViewModel(
        Mock<IAuthorRepository>? authorRepository = null,
        Mock<IGenreRepository>? genreRepository = null,
        Mock<IPublisherRepository>? publisherRepository = null,
        Mock<IUserBookRepository>? userBookRepository = null) =>
        new(
            (authorRepository ?? new Mock<IAuthorRepository>()).Object,
            (genreRepository ?? new Mock<IGenreRepository>()).Object,
            (publisherRepository ?? new Mock<IPublisherRepository>()).Object,
            (userBookRepository ?? new Mock<IUserBookRepository>()).Object);

    private static Book CreateBook() =>
        new("Images/A_sinner.png", "Книга", "Опис книги", "Українська", 2024, 10, 20, 30)
        {
            id_book = 40
        };

    private static User CreateUser() =>
        new("reader", "password-hash", "Читач", "Користувач", "reader@example.com",
            new DateTime(2000, 1, 1), new DateTime(2020, 1, 1), "User")
        {
            id_user = 50
        };
}
