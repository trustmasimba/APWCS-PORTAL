using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Portal.Models;
using Portal.ManageEmployments.Models;

namespace Portal.CustomValidation
{
    public class Min16Years : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var person = (Person)validationContext.ObjectInstance;

            if (person.BirthDate == null)
                return new ValidationResult("Date of Birth is required.");

            TimeSpan age = DateTime.Now - person.BirthDate;
            double preciseAge = (double)(age.Days / 365.25);

            return (preciseAge >= 16 && preciseAge <= 65)
                ? ValidationResult.Success
                : new ValidationResult("Person should be between 16 and 65 years.");
        }
    }
}
