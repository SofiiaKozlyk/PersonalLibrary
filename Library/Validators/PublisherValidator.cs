using System.Text.RegularExpressions;

namespace Library.Validators;

public static class PublisherValidator
{
    private const string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

    public static string? Validate(string name, string email, string country)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(country))
        {
            return "Заповніть усі поля!";
        }

        if (!Regex.IsMatch(email, EmailPattern))
            return "Ви неправильно ввели електронну адресу видавництва!";

        return null;
    }
}
