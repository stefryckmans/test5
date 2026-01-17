using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Models;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

namespace BarkBuddyApi.Helpers
{
    public static class PasswordRegexValidator
    {
        public static RegisterResultDto Evaluate(string userPassword)
        {
            var registerResult = new RegisterResultDto();

            Dictionary<string, string> rules = new Dictionary<string, string>()
            {
                { "(?=.*[a-z])", "Must contain at least one lowercase letter" },
                { "(?=.*[A-Z])", "Must container at leat one uppercase letter"},
                { "*{.,6}$", "Must be 6 characters long" },
                { "(?=.*\\d)", "Must container at least 1 number"}
            };

            foreach (var kvp in rules)
                if (!Regex.IsMatch(userPassword, kvp.Key))
                {
                    registerResult.Errors.Add(new FieldError
                    {
                        Field = "Password",
                        Message = $"{kvp.Value}"
                    });
                }

            return registerResult;
        }
    }
}
