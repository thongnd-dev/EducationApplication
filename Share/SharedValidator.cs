using System.Text.RegularExpressions;

//Dùng cho validate input:
namespace EducationApplication.Share
{
    public static class SharedValidator
    {
        public static bool IsEmpty(string value)
            => string.IsNullOrWhiteSpace(value);

        public static bool IsEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static bool IsPhone(string phone)
            => Regex.IsMatch(phone, @"^(0|\+84)[0-9]{9}$");

        public static bool IsNumber(string number)
            => int.TryParse(number, out _);

        public static bool MinLength(string value, int len)
            => value.Length >= len;

        public static bool MaxLength(string value, int len)
            => value.Length <= len;
    }
}
