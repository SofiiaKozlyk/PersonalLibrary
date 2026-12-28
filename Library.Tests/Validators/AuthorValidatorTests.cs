using Library.Validators;
using Xunit;

namespace Library.Tests.Validators;

public class AuthorValidatorTests
{
    [Fact]
    public void Validate_WhenAllValuesAreValid_ReturnsNull()
    {
        Assert.Null(ValidateAuthor());
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("birthday")]
    [InlineData("country")]
    public void Validate_WhenARequiredFieldIsBlank_ReturnsRequiredMessage(string field)
    {
        var firstName = field == "firstName" ? "" : "Тарас";
        var lastName = field == "lastName" ? " " : "Шевченко";
        var birthday = field == "birthday" ? "" : "09.03.1814";
        var country = field == "country" ? " " : "Україна";

        Assert.Equal("Заповніть усі поля!", AuthorValidator.Validate(firstName, lastName, birthday, country));
    }

    [Fact]
    public void Validate_WhenFirstNameIsInvalid_ReturnsFirstNameMessage()
    {
        Assert.Equal("Ви неправильно ввели ім'я автора!", ValidateAuthor(firstName: "Taras"));
    }

    [Fact]
    public void Validate_WhenLastNameIsInvalid_ReturnsLastNameMessage()
    {
        Assert.Equal("Ви неправильно ввели прізвище автора!", ValidateAuthor(lastName: "Shevchenko"));
    }

    [Theory]
    [InlineData("not-a-date")]
    [InlineData("31.02.1814")]
    public void Validate_WhenBirthdayIsInvalid_ReturnsBirthdayMessage(string birthday)
    {
        Assert.Equal("Ви неправильно ввели день народження автора!", ValidateAuthor(birthday: birthday));
    }

    [Fact]
    public void Validate_WhenBirthdayIsToday_ReturnsBirthdayMessage()
    {
        Assert.Equal("Ви неправильно ввели день народження автора!", ValidateAuthor(birthday: DateTime.Today.ToString("dd.MM.yyyy")));
    }

    private static string? ValidateAuthor(
        string firstName = "Тарас",
        string lastName = "Шевченко",
        string birthday = "09.03.1814",
        string country = "Україна") =>
        AuthorValidator.Validate(firstName, lastName, birthday, country);
}
