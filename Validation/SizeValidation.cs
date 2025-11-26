using System.ComponentModel.DataAnnotations;

namespace lessoon1.Validation
{
    public class SizeValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string title && title.Length < 3)
                return new ValidationResult("the tutle must be more length ");
            return ValidationResult.Success;
        }
    }
}
