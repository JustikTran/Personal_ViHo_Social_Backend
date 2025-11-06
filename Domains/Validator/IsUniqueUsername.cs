using System.ComponentModel.DataAnnotations;
using ViHoBackend.Data;

namespace ViHoBackend.Domains.Validator
{
    public class IsUniqueUsername : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult("Username cannot be null.");
            }
            var dbContext = (AppDbContext)validationContext.GetService(typeof(AppDbContext))!;
            var username = value.ToString()!;
            bool exists = dbContext.Users.Any(u => u.Username == username);
            if (exists)
            {
                return new ValidationResult("Username already exists.");
            }
            return ValidationResult.Success;
        }
    }
}
