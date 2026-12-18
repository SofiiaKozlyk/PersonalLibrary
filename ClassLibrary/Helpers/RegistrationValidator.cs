using System.Text;
using System.Text.RegularExpressions;

namespace ClassLibrary.Helpers;

public static class RegistrationValidator
{
    private const string NamePattern = @"^[А-ЩЬЮЯҐЄІЇ][а-щьюяґєії']*$";
    private const string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

    public static string? Validate(string firstName, string lastName, string login, string password, string email, string birthday)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(birthday))
        {
            return "Заповніть усі поля!";
        }

        if (!Regex.IsMatch(firstName, NamePattern))
            return "Ви неправильно ввели своє ім'я!";

        if (!Regex.IsMatch(lastName, NamePattern))
            return "Ви неправильно ввели своє прізвище!";

        if (login.Length > 50)
            return "Логін не повинен перевищувати 50 символів!";

        if (password.Length < 8)
            return "Пароль повинен містити щонайменше 8 символів!";

        if (Encoding.UTF8.GetByteCount(password) > 72)
            return "Пароль занадто довгий!";

        if (!Regex.IsMatch(email, EmailPattern))
            return "Ви неправильно ввели свою електронну адресу!";

        if (!DateTime.TryParseExact(
                birthday,
                "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime birthDate) ||
            birthDate >= DateTime.Today)
        {
            return "Ви неправильно ввели свій день народження!";
        }

        return null;
    }
}
