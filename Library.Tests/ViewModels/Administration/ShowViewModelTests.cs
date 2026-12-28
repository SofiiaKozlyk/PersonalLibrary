using ClassLibrary.Entities;
using Library.Models;
using Library.Models.Enums;
using Library.Services.Dialogs;
using Moq;
using Xunit;

namespace Library.Tests.ViewModels.Administration;

public class ShowViewModelTests
{
    [Theory]
    [InlineData(AdminTable.Author)]
    [InlineData(AdminTable.Publisher)]
    [InlineData(AdminTable.Genre)]
    [InlineData(AdminTable.User)]
    [InlineData(AdminTable.Book)]
    [InlineData(AdminTable.AddBook)]
    public void Constructor_LoadsRecordsFromSelectedRepository(AdminTable table)
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var record = new object();
        repositories.SetupGetAll(table, new List<object> { record });

        var viewModel = repositories.CreateViewModel(table, AdminAction.View, new Mock<IDialogService>().Object);

        Assert.Same(record, Assert.Single(viewModel.Items));
        repositories.VerifyGetAll(table);
    }

    [Fact]
    public void ActionFlags_ReflectEditAndDeleteModes()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var dialogs = new Mock<IDialogService>();

        var editViewModel = repositories.CreateViewModel(AdminTable.Book, AdminAction.Edit, dialogs.Object);
        var deleteViewModel = repositories.CreateViewModel(AdminTable.Book, AdminAction.Delete, dialogs.Object);

        Assert.True(editViewModel.CanEdit);
        Assert.False(editViewModel.CanDelete);
        Assert.False(editViewModel.IsReadOnly);
        Assert.True(deleteViewModel.CanDelete);
        Assert.False(deleteViewModel.CanEdit);
        Assert.True(deleteViewModel.IsReadOnly);
    }

    [Fact]
    public void DeleteSelected_WhenNoRecordIsSelected_ShowsError()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var dialogs = new Mock<IDialogService>();
        var viewModel = repositories.CreateViewModel(AdminTable.Book, AdminAction.Delete, dialogs.Object);

        viewModel.DeleteSelectedCommand.Execute(null);

        dialogs.Verify(x => x.ShowError("Виберіть запис для видалення!"), Times.Once);
        dialogs.Verify(x => x.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        repositories.VerifyNoDelete();
    }

    [Fact]
    public void DeleteSelected_WhenDeletionIsCancelled_DoesNotDeleteRecord()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var dialogs = new Mock<IDialogService>();
        dialogs.Setup(x => x.ShowConfirmation(
            "Ви дійсно хочете видалити цей запис?",
            "Підтвердження видалення")).Returns(false);
        var viewModel = repositories.CreateViewModel(AdminTable.Book, AdminAction.Delete, dialogs.Object);
        var book = CreateBook();
        viewModel.SelectedItem = book;

        viewModel.DeleteSelectedCommand.Execute(null);

        dialogs.Verify(x => x.ShowConfirmation(
            "Ви дійсно хочете видалити цей запис?",
            "Підтвердження видалення"), Times.Once);
        repositories.VerifyNoDelete();
        Assert.Same(book, viewModel.SelectedItem);
    }

    [Theory]
    [InlineData(AdminTable.Author)]
    [InlineData(AdminTable.Publisher)]
    [InlineData(AdminTable.Genre)]
    [InlineData(AdminTable.User)]
    [InlineData(AdminTable.Book)]
    [InlineData(AdminTable.AddBook)]
    public void DeleteSelected_WhenConfirmed_DeletesFromSelectedRepositoryAndReloads(AdminTable table)
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var dialogs = new Mock<IDialogService>();
        dialogs.Setup(x => x.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
        var viewModel = repositories.CreateViewModel(table, AdminAction.Delete, dialogs.Object);
        var record = CreateRecord(table);
        viewModel.SelectedItem = record;

        viewModel.DeleteSelectedCommand.Execute(null);

        repositories.VerifyDelete(table, record);
        repositories.VerifyGetAll(table, Times.Exactly(2));
        Assert.Null(viewModel.SelectedItem);
        Assert.Empty(viewModel.Items);
    }

    [Fact]
    public void UpdateItem_WhenEntityAndPropertyAreValid_UpdatesAndReloads()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var viewModel = repositories.CreateViewModel(
            AdminTable.Book, AdminAction.Edit, new Mock<IDialogService>().Object);
        var book = CreateBook();

        viewModel.UpdateItemCommand.Execute(new CellEditInfo { Entity = book, PropertyName = "Name" });

        repositories.Books.Verify(x => x.Update(book, "Name"), Times.Once);
        repositories.Books.Verify(x => x.GetAll(), Times.Exactly(2));
    }

    [Fact]
    public void UpdateItem_WhenPropertyIsBlank_DoesNotUpdateOrReload()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var viewModel = repositories.CreateViewModel(
            AdminTable.Book, AdminAction.Edit, new Mock<IDialogService>().Object);
        var book = CreateBook();

        viewModel.UpdateItemCommand.Execute(new CellEditInfo { Entity = book, PropertyName = " " });

        repositories.Books.Verify(x => x.Update(It.IsAny<Book>(), It.IsAny<string>()), Times.Never);
        repositories.Books.Verify(x => x.GetAll(), Times.Once);
    }

    [Fact]
    public void UpdateItem_WhenRepositoryThrows_ShowsErrorAndReloads()
    {
        var repositories = new ShowViewModelRepositoryMocks();
        var dialogs = new Mock<IDialogService>();
        var viewModel = repositories.CreateViewModel(AdminTable.Book, AdminAction.Edit, dialogs.Object);
        var book = CreateBook();
        repositories.Books
            .Setup(x => x.Update(book, "Name"))
            .Throws(new InvalidOperationException("write failed"));

        viewModel.UpdateItemCommand.Execute(new CellEditInfo { Entity = book, PropertyName = "Name" });

        dialogs.Verify(x => x.ShowError("Не вдалося зберегти зміни: write failed"), Times.Once);
        repositories.Books.Verify(x => x.GetAll(), Times.Exactly(2));
    }

    private static Book CreateBook() =>
        new("__missing_test_image__.png", "Книга", "Опис", "Українська", 2024, 1, 1, 1);

    private static object CreateRecord(AdminTable table) =>
        table switch
        {
            AdminTable.Author => new Author("Автор", "Прізвище", new DateTime(1980, 1, 1), "Україна"),
            AdminTable.Publisher => new Publisher("Видавництво", "info@example.com", "Україна"),
            AdminTable.Genre => new Genre("Жанр", "Опис"),
            AdminTable.User => new User("reader", "hash", "Ім'я", "Прізвище", "reader@example.com",
                new DateTime(1990, 1, 1), new DateTime(2020, 1, 1), "User"),
            AdminTable.Book => CreateBook(),
            AdminTable.AddBook => new AddBook(1, 2, "Читаю"),
            _ => throw new ArgumentOutOfRangeException(nameof(table), table, null)
        };
}
