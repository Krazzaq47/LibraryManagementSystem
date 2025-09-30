using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Utils
{
    public class EmailValidator : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null) return false;

            var email = value.ToString();
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
    }
}
