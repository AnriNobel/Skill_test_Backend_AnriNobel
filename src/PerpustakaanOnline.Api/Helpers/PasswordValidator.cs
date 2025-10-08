using System.Text.RegularExpressions;

namespace PerpustakaanOnline.Api.Helpers
{
    public static class PasswordValidator
    {
        private static Regex _regex = new Regex("^(?=.*[A-Z])[A-Za-z0-9]{8,}$");
        public static bool IsValid(string password) => _regex.IsMatch(password);
    }
}
