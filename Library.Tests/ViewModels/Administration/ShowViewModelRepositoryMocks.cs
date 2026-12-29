using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Models.Enums;
using Library.Services.Dialogs;
using Library.ViewModels.Administration;
using Moq;

namespace Library.Tests.ViewModels.Administration;

internal sealed class ShowViewModelRepositoryMocks
{
    public Mock<IAuthorRepository> Authors { get; } = new();
    public Mock<IPublisherRepository> Publishers { get; } = new();
    public Mock<IGenreRepository> Genres { get; } = new();
    public Mock<IUserRepository> Users { get; } = new();
    public Mock<IBookRepository> Books { get; } = new();
    public Mock<IUserBookRepository> UserBooks { get; } = new();

    public ShowViewModelRepositoryMocks()
    {
        Authors.Setup(x => x.GetAll()).Returns(new List<object>());
        Publishers.Setup(x => x.GetAll()).Returns(new List<object>());
        Genres.Setup(x => x.GetAll()).Returns(new List<object>());
        Users.Setup(x => x.GetAll()).Returns(new List<object>());
        Books.Setup(x => x.GetAll()).Returns(new List<object>());
        UserBooks.Setup(x => x.GetAll()).Returns(new List<object>());
    }

    public void SetupGetAll(AdminTable table, List<object> records)
    {
        switch (table)
        {
            case AdminTable.Author:
                Authors.Setup(x => x.GetAll()).Returns(records);
                break;
            case AdminTable.Publisher:
                Publishers.Setup(x => x.GetAll()).Returns(records);
                break;
            case AdminTable.Genre:
                Genres.Setup(x => x.GetAll()).Returns(records);
                break;
            case AdminTable.User:
                Users.Setup(x => x.GetAll()).Returns(records);
                break;
            case AdminTable.Book:
                Books.Setup(x => x.GetAll()).Returns(records);
                break;
            case AdminTable.AddBook:
                UserBooks.Setup(x => x.GetAll()).Returns(records);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(table), table, null);
        }
    }

    public ShowViewModel CreateViewModel(AdminTable table, AdminAction action, IDialogService dialogService) =>
        new(table, action, Authors.Object, Publishers.Object, Genres.Object, Users.Object, Books.Object,
            UserBooks.Object, dialogService);

    public void VerifyGetAll(AdminTable table, Times? times = null)
    {
        var expectedTimes = times ?? Times.Once();
        switch (table)
        {
            case AdminTable.Author:
                Authors.Verify(x => x.GetAll(), expectedTimes);
                break;
            case AdminTable.Publisher:
                Publishers.Verify(x => x.GetAll(), expectedTimes);
                break;
            case AdminTable.Genre:
                Genres.Verify(x => x.GetAll(), expectedTimes);
                break;
            case AdminTable.User:
                Users.Verify(x => x.GetAll(), expectedTimes);
                break;
            case AdminTable.Book:
                Books.Verify(x => x.GetAll(), expectedTimes);
                break;
            case AdminTable.AddBook:
                UserBooks.Verify(x => x.GetAll(), expectedTimes);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(table), table, null);
        }
    }

    public void VerifyDelete(AdminTable table, object record)
    {
        switch (table)
        {
            case AdminTable.Author:
                Authors.Verify(x => x.Delete((Author)record), Times.Once);
                break;
            case AdminTable.Publisher:
                Publishers.Verify(x => x.Delete((Publisher)record), Times.Once);
                break;
            case AdminTable.Genre:
                Genres.Verify(x => x.Delete((Genre)record), Times.Once);
                break;
            case AdminTable.User:
                Users.Verify(x => x.Delete((User)record), Times.Once);
                break;
            case AdminTable.Book:
                Books.Verify(x => x.Delete((Book)record), Times.Once);
                break;
            case AdminTable.AddBook:
                UserBooks.Verify(x => x.Delete((AddBook)record), Times.Once);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(table), table, null);
        }
    }

    public void VerifyNoDelete()
    {
        Authors.Verify(x => x.Delete(It.IsAny<Author>()), Times.Never);
        Publishers.Verify(x => x.Delete(It.IsAny<Publisher>()), Times.Never);
        Genres.Verify(x => x.Delete(It.IsAny<Genre>()), Times.Never);
        Users.Verify(x => x.Delete(It.IsAny<User>()), Times.Never);
        Books.Verify(x => x.Delete(It.IsAny<Book>()), Times.Never);
        UserBooks.Verify(x => x.Delete(It.IsAny<AddBook>()), Times.Never);
    }
}
