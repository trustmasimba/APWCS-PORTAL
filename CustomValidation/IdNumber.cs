using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Portal.Models;
using Portal.ManageEmployments.Models;

namespace Portal.CustomValidation
{
    public class IdNumber : ValidationAttribute
    {
        public string ErrorMsg { get; private set; }

        public string NationalIdNumber { get; set; }

        public string FormatedIdNumber(string idNumber)
        {
            return (FormatId(idNumber));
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

        private string _newIdNumber = "";

        private string FormatId(string idNumber)
        {
            _newIdNumber = RemoveDashes(idNumber);

            _newIdNumber = string.Concat(_newIdNumber.AsSpan(0, 2), "-", _newIdNumber.AsSpan(2, _newIdNumber.Length - 4), _newIdNumber.AsSpan(_newIdNumber.Length - 2, 2));
            return _newIdNumber;
        }


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            Person person = (Person)validationContext.ObjectInstance;

            if (person.NationalityCode == 1)
            {
                return (IsValidIdNumber(person.IDNumber))
                    ? ValidationResult.Success
                    : new ValidationResult("In valid ID number format.");
            }
            return ValidationResult.Success;
        }

        private bool IsValidIdNumber(string idNumber)
        {
            try
            {
                idNumber = RemoveDashes(idNumber).ToUpper();
                idNumber = idNumber.Trim();
                if (idNumber == "")
                    throw new ApplicationException("National Id Number must be entered.");
                
                if (idNumber.Length < 11)
                    throw new ApplicationException("National Id Number must be 11 characters or more in Length.");
                
                int numchks = idNumber.Select(c => (int)c).Count(n => n is < 48 or > 57);

                if (numchks != 1)
                    throw new ApplicationException("National Id Number contains Zero or more than one check letters");
                
                int specifiedCheckLetter = Convert.ToChar(idNumber.Substring(idNumber.Length - 3, 1));

                if (specifiedCheckLetter is < 65 or > 91)
                {
                    const string errorMessage = "The check letter is either not entered or is not placed appropriately";
                    throw new ApplicationException(errorMessage);
                }
                
                int beforeCheckLetter = Convert.ToInt32(idNumber[..^3]);
                
                int h = beforeCheckLetter % 23;
                char checkLetter = Convert.ToChar("ZABCDEFGHJKLMNPQRSTVWXY".Substring(beforeCheckLetter % 23, 1));
                
                if (checkLetter != (char)specifiedCheckLetter)
                    throw new ApplicationException("Invalid check letter must be specified as " + "...");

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

