using Library.Validators;
using Xunit;

namespace Library.Tests.Validators;

public class RegistrationValidatorTests
{
    [Fact]
    public void Validate_WhenAllValuesAreValid_ReturnsNull()
    {
        Assert.Null(ValidateRegistration());
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("login")]
    [InlineData("password")]
    [InlineData("email")]
    [InlineData("birthday")]
    public void Validate_WhenARequiredFieldIsBlank_ReturnsRequiredMessage(string field)
    {
        var firstName = field == "firstName" ? " " : "Олена";
        var lastName = field == "lastName" ? "" : "Мельник";
        var login = field == "login" ? "" : "olena";
        var password = field == "password" ? " " : "password1";
        var email = field == "email" ? "" : "olena@example.com";
        var birthday = field == "birthday" ? "" : Yesterday();

        Assert.Equal("Заповніть усі поля!", RegistrationValidator.Validate(firstName, lastName, login, password, email, birthday));
    }

    [Theory]
    [InlineData("Olena", "Ви неправильно ввели своє ім'я!")]
    public void Validate_WhenFirstNameIsInvalid_ReturnsNameMessage(string firstName, string expectedMessage)
    {
        Assert.Equal(expectedMessage, ValidateRegistration(firstName: firstName));
    }

    [Fact]
    public void Validate_WhenLastNameIsInvalid_ReturnsLastNameMessage()
    {
        Assert.Equal("Ви неправильно ввели своє прізвище!", ValidateRegistration(lastName: "Melnyk"));
    }

    [Fact]
    public void Validate_WhenLoginExceedsFiftyCharacters_ReturnsLoginMessage()
    {
        Assert.Equal("Логін не повинен перевищувати 50 символів!", ValidateRegistration(login: new string('a', 51)));
    }

    [Fact]
    public void Validate_WhenLoginHasFiftyCharacters_ReturnsNull()
    {
        Assert.Null(ValidateRegistration(login: new string('a', 50)));
    }

    [Theory]
    [InlineData(7, "Пароль повинен містити щонайменше 8 символів!")]
    [InlineData(73, "Пароль занадто довгий!")]
    public void Validate_WhenPasswordIsOutsideSupportedLength_ReturnsPasswordMessage(int length, string expectedMessage)
    {
        Assert.Equal(expectedMessage, ValidateRegistration(password: new string('a', length)));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(72)]
    public void Validate_WhenPasswordIsAtLengthBoundary_ReturnsNull(int length)
    {
        Assert.Null(ValidateRegistration(password: new string('a', length)));
    }

    [Fact]
    public void Validate_WhenUtf8PasswordIsAtByteLimit_ReturnsNull()
    {
        Assert.Null(ValidateRegistration(password: new string('я', 36)));
    }

    [Fact]
    public void Validate_WhenUtf8PasswordExceedsByteLimit_ReturnsLongPasswordMessage()
    {
        Assert.Equal("Пароль занадто довгий!", ValidateRegistration(password: new string('я', 37)));
    }

    [Fact]
    public void Validate_WhenEmailIsInvalid_ReturnsEmailMessage()
    {
        Assert.Equal("Ви неправильно ввели свою електронну адресу!", ValidateRegistration(email: "not-an-email"));
    }

    [Theory]
    [InlineData("31.02.2000")]
    public void Validate_WhenBirthdayIsInvalid_ReturnsBirthdayMessage(string birthday)
    {
        Assert.Equal("Ви неправильно ввели свій день народження!", ValidateRegistration(birthday: birthday));
    }

    [Fact]
    public void Validate_WhenBirthdayIsToday_ReturnsBirthdayMessage()
    {
        Assert.Equal("Ви неправильно ввели свій день народження!", ValidateRegistration(birthday: DateTime.Today.ToString("dd.MM.yyyy")));
    }

    private static string? ValidateRegistration(
        string firstName = "Олена",
        string lastName = "Мельник",
        string login = "olena",
        string password = "password1",
        string email = "olena@example.com",
        string? birthday = null) =>
        RegistrationValidator.Validate(
            firstName,
            lastName,
            login,
            password,
            email,
            birthday ?? Yesterday());

    private static string Yesterday() => DateTime.Today.AddDays(-1).ToString("dd.MM.yyyy");
}
