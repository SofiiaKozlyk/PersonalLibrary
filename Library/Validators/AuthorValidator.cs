using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Library.Validators;

public static class AuthorValidator
{
    private const string NamePattern = @"^[А-ЩЬЮЯҐЄІЇ][а-щьюяґєії']*$";

    public static string? Validate(string firstName, string lastName, string birthday, string country)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(birthday) ||
            string.IsNullOrWhiteSpace(country))
        {
            return "Заповніть усі поля!";
        }

        if (!Regex.IsMatch(firstName, NamePattern))
            return "Ви неправильно ввели ім'я автора!";

        if (!Regex.IsMatch(lastName, NamePattern))
            return "Ви неправильно ввели прізвище автора!";

        if (!DateTime.TryParseExact(
                birthday,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime birthDate) ||
            birthDate >= DateTime.Today)
        {
            return "Ви неправильно ввели день народження автора!";
        }

        return null;
    }
}
