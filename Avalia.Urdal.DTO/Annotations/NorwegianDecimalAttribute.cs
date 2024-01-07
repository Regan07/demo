
using System;
using System.ComponentModel.DataAnnotations;

namespace Avalia.Urdal.DTO.Annotations
{

    //[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    //public class NorwegianDecimalAttribute : ValidationAttribute
    //{
    //    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    //    {
    //        if (value != null && value is string stringValue)
    //        {
    //            // Replace comma with dot before parsing
    //            stringValue = stringValue.Replace(',', '.');

    //            if (decimal.TryParse(stringValue, out _))
    //            {
    //                return ValidationResult.Success;
    //            }
    //        }

    //        return new ValidationResult("Invalid Norwegian decimal format.");
    //    }
    //}

    [AttributeUsage(AttributeTargets.Property)]
    public class NorwegianDecimalAttribute : Attribute
    {

    }
}
