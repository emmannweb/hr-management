using System.Text.RegularExpressions;

namespace HrManagement.Shared.Helper
{
    public static class Validations
    {
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsValidEmail(string email)
        {
            return EmailRegex.IsMatch(email.Trim());
        }
    }
}
