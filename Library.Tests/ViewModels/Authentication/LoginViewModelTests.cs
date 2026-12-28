using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Library.Services.Dialogs;
using Library.Services.Security;
using Library.ViewModels.Authentication;
using Moq;
using Xunit;

namespace Library.Tests.ViewModels.Authentication;

public class LoginViewModelTests
{
    [Theory]
    [InlineData("", "password")]
    [InlineData("reader", " ")]
    public void LoginCommand_WhenCredentialsAreBlank_ShowsRequiredFieldsError(
        string login,
        string password)
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        var viewModel = new LoginViewModel(users.Object, dialogs.Object)
        {
            Login = login,
            Password = password
        };

        viewModel.LoginUserCommand.Execute(null);

        dialogs.Verify(x => x.ShowError("Введіть логін і пароль!"), Times.Once);
        users.Verify(x => x.GetByLogin(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void LoginCommand_WhenPasswordDoesNotMatch_ShowsInvalidCredentialsError()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        var user = CreateUser(PasswordHasher.Hash("correct-password"));
        users.Setup(x => x.GetByLogin("reader")).Returns(user);
        var viewModel = new LoginViewModel(users.Object, dialogs.Object)
        {
            Login = "reader",
            Password = "wrong-password"
        };
        var loginSucceeded = false;
        viewModel.LoginSucceeded += _ => loginSucceeded = true;

        viewModel.LoginUserCommand.Execute(null);

        dialogs.Verify(x => x.ShowError("Неправильний логін або пароль!"), Times.Once);
        users.Verify(x => x.Update(It.IsAny<User>()), Times.Never);
        Assert.False(loginSucceeded);
    }

    [Fact]
    public void LoginCommand_WhenHashedPasswordMatches_LogsInWithoutChangingHash()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        var originalHash = PasswordHasher.Hash("correct-password");
        var user = CreateUser(originalHash);
        users.Setup(x => x.GetByLogin("reader")).Returns(user);
        var viewModel = new LoginViewModel(users.Object, dialogs.Object)
        {
            Login = " reader ",
            Password = "correct-password"
        };
        User? loggedInUser = null;
        viewModel.LoginSucceeded += value => loggedInUser = value;

        viewModel.LoginUserCommand.Execute(null);

        users.Verify(x => x.GetByLogin("reader"), Times.Once);
        users.Verify(x => x.Update(It.IsAny<User>()), Times.Never);
        Assert.Same(user, loggedInUser);
        Assert.Equal(originalHash, user.Password);
    }

    [Fact]
    public void LoginCommand_WhenLegacyPasswordMatches_RehashesPasswordAndLogsIn()
    {
        var users = new Mock<IUserRepository>();
        var dialogs = new Mock<IDialogService>();
        var user = CreateUser("correct-password");
        users.Setup(x => x.GetByLogin("reader")).Returns(user);
        var viewModel = new LoginViewModel(users.Object, dialogs.Object)
        {
            Login = "reader",
            Password = "correct-password"
        };
        User? loggedInUser = null;
        viewModel.LoginSucceeded += value => loggedInUser = value;

        viewModel.LoginUserCommand.Execute(null);

        users.Verify(x => x.Update(user), Times.Once);
        Assert.True(PasswordHasher.IsHashed(user.Password));
        Assert.True(PasswordHasher.Verify("correct-password", user.Password));
        Assert.Same(user, loggedInUser);
    }

    private static User CreateUser(string password) =>
        new("reader", password, "Читач", "Користувач", "reader@example.com",
            new DateTime(1990, 1, 1), new DateTime(2020, 1, 1), "User");
}
