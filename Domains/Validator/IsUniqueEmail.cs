using System.ComponentModel.DataAnnotations;
using ViHoBackend.Data;

namespace ViHoBackend.Domains.Validator
{
    public class IsUniqueEmail : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult("Email cannot be null.");
            }
            var dbContext = (AppDbContext)validationContext.GetService(typeof(AppDbContext))!;
            var email = value.ToString()!;
            bool exists = dbContext.Users.Any(u => u.Email == email);
            if (exists)
            {
                return new ValidationResult("Email already exists.");
            }
            return ValidationResult.Success;
        }
    }
}
