using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_YitingLiu.Validation
{
    /// <summary>
    /// Custom validation attribute ensuring a DateTime property is strictly in the future.
    /// </summary>
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dateValue)
            {
                return dateValue > DateTime.Now;
            }
            return false;
        }
    }
}