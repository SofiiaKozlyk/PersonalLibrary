using Library.Validators;
using Xunit;

namespace Library.Tests.Validators;

public class BookValidatorTests
{
    [Fact]
    public void Validate_WhenAllValuesAreValid_ReturnsNull()
    {
        Assert.Null(ValidateBook());
    }

    [Theory]
    [InlineData("image")]
    [InlineData("name")]
    [InlineData("description")]
    [InlineData("language")]
    [InlineData("publicationYear")]
    public void Validate_WhenARequiredFieldIsBlank_ReturnsRequiredMessage(string field)
    {
        var image = field == "image" ? "" : "Images/book-cover.png";
        var name = field == "name" ? " " : "Назва книги";
        var description = field == "description" ? "" : "Опис";
        var language = field == "language" ? "" : "Українська";
        var publicationYear = field == "publicationYear" ? " " : "2024";

        Assert.Equal("Заповніть усі поля!", BookValidator.Validate(image, name, description, language, publicationYear));
    }

    [Theory]
    [InlineData("book-cover.png")]
    [InlineData("Images/book-cover.svg")]
    public void Validate_WhenImagePathIsInvalid_ReturnsImageMessage(string image)
    {
        Assert.Equal("Ви неправильно ввели шлях до зображення!", ValidateBook(image: image));
    }

    [Fact]
    public void Validate_WhenLanguageIsInvalid_ReturnsLanguageMessage()
    {
        Assert.Equal("Ви неправильно ввели мову!", ValidateBook(language: "English"));
    }

    [Fact]
    public void Validate_WhenPublicationYearIsNotAnInteger_ReturnsYearMessage()
    {
        Assert.Equal("Ви неправильно ввели рік видання!", ValidateBook(publicationYear: "20xx"));
    }

    private static string? ValidateBook(
        string image = "Images/book-cover.png",
        string name = "Назва книги",
        string description = "Опис",
        string language = "Українська",
        string publicationYear = "2024") =>
        BookValidator.Validate(image, name, description, language, publicationYear);
}
