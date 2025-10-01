using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Portal.AppClasses;

namespace Portal.ManageEmployments.Dto
{
    public class FindEmployeeRequestDto
    {
        [Required(ErrorMessage = "Search criteria is required.")]
        public string Criteria { get; set; }

        [Required(ErrorMessage ="Search Text is required.")]
        [ValidateFindPerson]
        public string SearchText { get; set; }

        public class ValidateFindPerson : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                IdNumber id = new();
                Regex validBPN = new(@"^\d{9}$");
                Regex validSSN = new(@"^([0-9]{7})([A-Z-a-z]{1})$");

                FindEmployeeRequestDto request = (FindEmployeeRequestDto)validationContext.ObjectInstance;

                if (request.SearchText == null)
                    return new ValidationResult(" Search Text is required.");

                if (request.Criteria == "BPN" && validBPN.IsMatch(request.SearchText) == false && request.SearchText.Length > 0)
                    return new ValidationResult("Please enter a valid Business Partner Number.");

                if (request.Criteria == "NID" && id.IsValidIdNumber(request.SearchText) == false && request.SearchText.Length > 0)
                    return new ValidationResult("Please enter a valid National Identity Number (e.g 63-123456A63).");

                if (request.Criteria == "SSN" && validSSN.IsMatch(request.SearchText) == false && request.SearchText.Length > 0)
                    return new ValidationResult("Please enter a valid Social Security Number.");

                if (request.Criteria == "OID" && request.SearchText.Length < 5)
                    return new ValidationResult("Please enter a valid Identity Number.");

                return ValidationResult.Success;
            }
        }
    }


}
