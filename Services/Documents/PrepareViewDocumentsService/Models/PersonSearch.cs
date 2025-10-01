using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Portal.AppClasses;
using Portal.CustomValidation;
using IdNumber = Portal.AppClasses.IdNumber;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class PersonSearch
    {
        [Required(ErrorMessage = "Please select search criteria.")]
        public string criteria { get; set; }

        [Required(ErrorMessage = "Please input a search phrase.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [CheckIdNumber]
        public string searchText { get; set; }

        public class CheckIdNumber : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                PersonSearch person = (PersonSearch)validationContext.ObjectInstance;
                Regex validBPN = new(@"^\d{9}$");
                Regex validSSN = new(@"^([0-9]{7})([A-Z-a-z]{1})$");
                IdNumber id = new();

                if (person.criteria == null)
                    return new ValidationResult("Please select search criteria.");


                if (person.criteria.Equals("NID"))
                    return person.criteria.Equals("NID") && id.IsValidIdNumber(person.searchText.Replace(" ", ""))
                        ? ValidationResult.Success
                        : new ValidationResult("Invalid Identity Number format.");

                if (person.criteria.Equals("SSN"))
                    return person.criteria.Equals("SSN") && validSSN.IsMatch(person.searchText)
                        ? ValidationResult.Success
                        : new ValidationResult("Invalid Social Security Number format.");

                if (person.criteria.Equals("BPN"))
                    return person.criteria.Equals("BPN") && validBPN.IsMatch(person.searchText)
                        ? ValidationResult.Success
                        : new ValidationResult("Invalid Businees Partner Number format.");

                return ValidationResult.Success;
            }
        }
    }
}