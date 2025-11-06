using System.ComponentModel.DataAnnotations;

namespace ViHoBackend.Domains.Validator
{
    public class IsGuid : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false;
            }
            bool isGuid = Guid.TryParse(value.ToString(), out Guid _);
            if (!isGuid)
            {
                return false;
            }
            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} is not a valid GUID.";
        }
    }
}
