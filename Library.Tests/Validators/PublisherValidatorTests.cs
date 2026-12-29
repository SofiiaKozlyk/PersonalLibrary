using Library.Validators;
using Xunit;

namespace Library.Tests.Validators;

public class PublisherValidatorTests
{
    [Fact]
    public void Validate_WhenAllValuesAreValid_ReturnsNull()
    {
        Assert.Null(PublisherValidator.Validate("Видавництво", "info@example.com", "Україна"));
    }

    [Theory]
    [InlineData("", "info@example.com", "Україна")]
    [InlineData("Видавництво", " ", "Україна")]
    [InlineData("Видавництво", "info@example.com", "")]
    public void Validate_WhenARequiredFieldIsBlank_ReturnsRequiredMessage(
        string name,
        string email,
        string country)
    {
        Assert.Equal("Заповніть усі поля!", PublisherValidator.Validate(name, email, country));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing-domain@")]
    public void Validate_WhenEmailIsInvalid_ReturnsEmailMessage(string email)
    {
        Assert.Equal("Ви неправильно ввели електронну адресу видавництва!", PublisherValidator.Validate("Видавництво", email, "Україна"));
    }
}
