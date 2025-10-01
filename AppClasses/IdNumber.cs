using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Portal.ManageEmployments.Models;

namespace Portal.AppClasses
{
    public class IdNumber : ValidationAttribute
    {
        public string ErrorMsg { get; private set; }

        public string NationalIdNumber { get; set; }

        public string FormatedIdNumber(string idNumber)
        {
            return FormatId(idNumber);
        }

        private static string RemoveDashes(string idNumber)
        {
            string newIdNumber = "";
            
            for (int i = 0; i < idNumber.Length; i++)
            {
                if (idNumber.Substring(i, 1) != "-")
                    newIdNumber += idNumber.Substring(i, 1);
            }
            return newIdNumber;
        }
        
        public string NewIdNumber = "";
        
        public string FormatId(string idNumber)
        {
            NewIdNumber = RemoveDashes(idNumber);

            NewIdNumber = string.Concat(
                NewIdNumber.AsSpan(0, 2),
                "-",
                NewIdNumber.AsSpan(2, NewIdNumber.Length - 4),
                NewIdNumber.AsSpan(NewIdNumber.Length - 2,
                    2));
            return NewIdNumber;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            Person person = (Person)validationContext.ObjectInstance;

            if (person.NationalityCode == 1)
            {
                return IsValidIdNumber(person.IDNumber)
                    ? ValidationResult.Success
                    : new ValidationResult("In valid ID number format.");
            }
            return ValidationResult.Success;
        }

        public bool IsValidIdNumber(string idNumber)
        {
            try
            {
                idNumber = RemoveDashes(idNumber).ToUpper();
                idNumber = idNumber.Trim();
                if (idNumber == "")
                    throw new ApplicationException("National Id Number must be entered");
                
                if (idNumber.Length < 11)
                    throw new ApplicationException("National Id Number must be 11 Characters or more in Length");
                
                int numberChecker = idNumber.Select(c => (int)c).Count(n => n is < 48 or > 57);

                if (numberChecker != 1)
                    throw new ApplicationException("National Id Number contains Zero or more than one check letters");
                
                int specifiedCheckLetter = Convert.ToChar(idNumber.Substring(idNumber.Length - 3, 1));

                if (specifiedCheckLetter is < 65 or > 91)
                {
                    const string errorMessage = "The check letter is either not entered or isn't placed appropriately";
                    throw new ApplicationException(errorMessage);
                }
                
                int beforeCheckLetter = Convert.ToInt32(idNumber.Substring(0, idNumber.Length - 3));
                const string alphabeticLetter = "ZABCDEFGHJKLMNPQRSTVWXY";
                char checkLetter = Convert.ToChar(alphabeticLetter.Substring(beforeCheckLetter % 23, 1));
                
                if (checkLetter != (char)specifiedCheckLetter)
                    throw new ApplicationException("Invalid Check letter must be specified as " + "...");

                return true;
            }
            catch (Exception exception)
            {
                ErrorMsg = exception.Message;
                return false;
            }
        }
    }
}

