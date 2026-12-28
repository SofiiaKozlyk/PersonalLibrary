using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Models;
using Library.ViewModels.Books;
using Moq;
using Xunit;

namespace Library.Tests.ViewModels.Books;

public class BookCatalogViewModelTests
{
    [Fact]
    public void LoadSearchResults_QueriesRepositoryAndReplacesBooks()
    {
        var repository = new Mock<IBookRepository>();
        var existingBook = CreateBook(1, "Existing book");
        var resultBook = CreateBook(2, "Search result");
        repository.Setup(x => x.SearchBooks("mystery")).Returns(new List<Book> { resultBook });
        var viewModel = new BookCatalogViewModel(repository.Object);
        viewModel.Books.Add(new BookCatalogItem(existingBook));

        viewModel.LoadSearchResults("mystery");

        repository.Verify(x => x.SearchBooks("mystery"), Times.Once);
        var item = Assert.Single(viewModel.Books);
        Assert.Same(resultBook, item.Book);
        Assert.Equal("Search result", item.Name);
    }

    [Fact]
    public void LoadMyBooks_QueriesRepositoryWithUserAndStatus()
    {
        var repository = new Mock<IBookRepository>();
        var book = CreateBook(3, "My book");
        repository.Setup(x => x.GetMyBooks(42, "Читаю")).Returns(new List<Book> { book });
        var viewModel = new BookCatalogViewModel(repository.Object);

        viewModel.LoadMyBooks(42, "Читаю");

        repository.Verify(x => x.GetMyBooks(42, "Читаю"), Times.Once);
        Assert.Same(book, Assert.Single(viewModel.Books).Book);
    }

    [Fact]
    public void LoadCatalog_QueriesRepositoryWithEveryFilterAndSort()
    {
        var repository = new Mock<IBookRepository>();
        var book = CreateBook(4, "Filtered book");
        repository.Setup(x => x.GetFilteredBooks(5, 2024, "Українська", 6, 7, "Назва"))
            .Returns(new List<Book> { book });
        var viewModel = new BookCatalogViewModel(repository.Object);
        var parameters = new BookCatalogPageParameters
        {
            GenreId = 5,
            Year = 2024,
            Language = "Українська",
            AuthorId = 6,
            PublisherId = 7,
            SortItem = "Назва",
            Window = null!,
            User = null!
        };

        viewModel.LoadCatalog(parameters);

        repository.Verify(x => x.GetFilteredBooks(5, 2024, "Українська", 6, 7, "Назва"), Times.Once);
        Assert.Same(book, Assert.Single(viewModel.Books).Book);
    }

    [Fact]
    public void ViewBookCommand_WhenGivenBook_RaisesViewBookRequested()
    {
        var viewModel = new BookCatalogViewModel(new Mock<IBookRepository>().Object);
        var book = CreateBook(5, "Selected book");
        Book? requestedBook = null;
        viewModel.ViewBookRequested += value => requestedBook = value;

        viewModel.ViewBookCommand.Execute(new BookCatalogItem(book));

        Assert.Same(book, requestedBook);
    }

    [Fact]
    public void ViewBookCommand_WhenGivenNull_DoesNotRaiseViewBookRequested()
    {
        var viewModel = new BookCatalogViewModel(new Mock<IBookRepository>().Object);
        var eventRaised = false;
        viewModel.ViewBookRequested += _ => eventRaised = true;

        viewModel.ViewBookCommand.Execute(null);

        Assert.False(eventRaised);
    }

    private static Book CreateBook(int id, string name) =>
        new("__missing_test_image__.png", name, "Description", "Українська", 2024, 1, 1, 1)
        {
            id_book = id
        };
}
