using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Services.Dialogs;
using Library.Services.Security;
using Library.ViewModels.Authentication;
using Moq;
using Xunit;

namespace Library.Tests.ViewModels.Authentication;

public class RegistrationViewModelTests
{
    [Fact]
    public void RegisterCommand_WhenInputIsInvalid_ShowsValidationErrorWithoutCheckingDuplicates()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        var viewModel = CreateViewModel(users, dialogs);
        SetValidDetails(viewModel);
        viewModel.FirstName = "Olena";

        viewModel.RegisterCommand.Execute(null);

        dialogs.Verify(x => x.ShowError("Ви неправильно ввели своє ім'я!"), Times.Once);
        users.Verify(x => x.ExistsByLoginOrEmail(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        users.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void RegisterCommand_WhenAccountAlreadyExists_ShowsDuplicateError()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        users.Setup(x => x.ExistsByLoginOrEmail("newreader", "new@example.com")).Returns(true);
        var viewModel = CreateViewModel(users, dialogs);
        SetValidDetails(viewModel, addWhitespace: true);

        viewModel.RegisterCommand.Execute(null);

        users.Verify(x => x.ExistsByLoginOrEmail("newreader", "new@example.com"), Times.Once);
        users.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
        dialogs.Verify(x => x.ShowError("Користувач з таким логіном або email вже існує!"), Times.Once);
    }

    [Fact]
    public void RegisterCommand_WhenDetailsAreValid_AddsNormalizedUserAndRaisesSuccess()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        User? addedUser = null;
        users.Setup(x => x.ExistsByLoginOrEmail("newreader", "new@example.com")).Returns(false);
        users.Setup(x => x.Add(It.IsAny<User>())).Callback<User>(user => addedUser = user);
        users.Setup(x => x.GetByLogin("newreader")).Returns(() => addedUser);
        var viewModel = CreateViewModel(users, dialogs);
        SetValidDetails(viewModel, addWhitespace: true);
        User? registeredUser = null;
        viewModel.RegistrationSucceeded += user => registeredUser = user;

        viewModel.RegisterCommand.Execute(null);

        Assert.NotNull(addedUser);
        Assert.Equal("Олена", addedUser.FirstName);
        Assert.Equal("Мельник", addedUser.LastName);
        Assert.Equal("newreader", addedUser.Login);
        Assert.Equal("new@example.com", addedUser.Email);
        Assert.Equal(new DateTime(1990, 1, 1), addedUser.Birthday);
        Assert.Equal(DateTime.Today, addedUser.RegistrationDate);
        Assert.Equal("User", addedUser.Status);
        Assert.True(PasswordHasher.IsHashed(addedUser.Password));
        Assert.True(PasswordHasher.Verify("password123", addedUser.Password));
        Assert.Same(addedUser, registeredUser);

        users.Verify(x => x.Add(addedUser), Times.Once);
        users.Verify(x => x.GetByLogin("newreader"), Times.Once);
        dialogs.Verify(x => x.ShowInformation("Користувача успішно зареєстровано!"), Times.Once);
    }

    [Fact]
    public void RegisterCommand_WhenAddingUserThrows_ShowsRegistrationError()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        users.Setup(x => x.ExistsByLoginOrEmail(It.IsAny<string>(), It.IsAny<string>())).Returns(false);
        users.Setup(x => x.Add(It.IsAny<User>())).Throws(new InvalidOperationException("write failed"));
        var viewModel = CreateViewModel(users, dialogs);
        SetValidDetails(viewModel);
        var registrationSucceeded = false;
        viewModel.RegistrationSucceeded += _ => registrationSucceeded = true;

        viewModel.RegisterCommand.Execute(null);

        dialogs.Verify(
            x => x.ShowError("Не вдалося зареєструвати користувача. Спробуйте ще раз."),
            Times.Once);
        Assert.False(registrationSucceeded);
    }

    private static RegistrationViewModel CreateViewModel(
        Mock<IUserRepository> users,
        Mock<IDialogService> dialogs) =>
        new(users.Object, dialogs.Object);

    private static void SetValidDetails(RegistrationViewModel viewModel, bool addWhitespace = false)
    {
        viewModel.FirstName = addWhitespace ? " Олена " : "Олена";
        viewModel.LastName = addWhitespace ? " Мельник " : "Мельник";
        viewModel.Login = addWhitespace ? " newreader " : "newreader";
        viewModel.Password = "password123";
        viewModel.Email = addWhitespace ? " new@example.com " : "new@example.com";
        viewModel.Birthday = addWhitespace ? " 01.01.1990 " : "01.01.1990";
    }
}
