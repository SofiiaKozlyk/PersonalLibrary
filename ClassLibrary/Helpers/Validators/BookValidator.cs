using System.Text.RegularExpressions;

namespace ClassLibrary.Helpers.Validators;

public static class BookValidator
{
    private const string NamePattern = @"^[А-ЩЬЮЯҐЄІЇ][а-щьюяґєії']*$";
    private const string ImagePattern = @"^Images\/[a-zA-Z0-9_-]+\.(png|jpg|jpeg|gif)$";

    public static string? Validate(string image, string name, string description, string language, string publicationYear)
    {
        if (string.IsNullOrWhiteSpace(image) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description) ||
            string.IsNullOrWhiteSpace(language) ||
            string.IsNullOrWhiteSpace(publicationYear))
        {
            return "Заповніть усі поля!";
        }

        if (!Regex.IsMatch(image, ImagePattern))
            return "Ви неправильно ввели шлях до зображення!";

        if (!Regex.IsMatch(language, NamePattern))
            return "Ви неправильно ввели мову!";

        if (!int.TryParse(publicationYear, out _))
            return "Ви неправильно ввели рік видання!";

        return null;
    }
}
