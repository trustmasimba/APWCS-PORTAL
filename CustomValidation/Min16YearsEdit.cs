using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Portal.Models;
using Portal.ManageEmployments.Models;

namespace Portal.CustomValidation
{
    public class Min16YearsEdit : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var person = (PersonIDAddress)validationContext.ObjectInstance;

            if (person.BirthDate == null)
                return new ValidationResult("Date of Birth is required.");

            //var age = DateTime - person.BirthDate.Year;

            TimeSpan age = DateTime.Now - person.BirthDate;
            double preciseAge = (int)(age.Days / 365.25) + (double)(age.Days / 365.25);

            return (preciseAge >= 16)
                ? ValidationResult.Success
                : new ValidationResult("Person should be at least 16 years old.");
        }
    }
}
