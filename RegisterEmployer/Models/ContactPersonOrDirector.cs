using Newtonsoft.Json;
using Portal.CustomValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Models
{
    public class ContactPersonOrDirector
    {
        public int Id { get; set; }
        public string ssnNumber { get; set; }

        [Required(ErrorMessage = "ID Number is required")]
        [ContactPersonOrDirectorIdNumber]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string nationalIDNumber { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title :")]
        public string Title { get; set; }

        [Required(ErrorMessage = "FirstName is required")]
        [RegularExpression(@"^[a-zA-Z .'-]{1,100}$", ErrorMessage = "First Name should contain alphabetic charachers only.")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "First Name :")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z ,.'-]{1,100}$", ErrorMessage = "Surname should contain alphabetic charachers only.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "Surname :")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender :")]
        public string Gender { get; set; }

        [IsNotGreaterThanNow]
        [DirectorAge]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Marital status is required")]
        [Display(Name = "Marital Status :")]
        public int MaritalStatusCode { get; set; }

        //[IsLessThanCompanyCommencementDate]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Start Date is required")]

        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationality :")]
        public int Nationality { get; set; }

        [Required(ErrorMessage = "Citizenship is required")]
        [Display(Name = "Cirizenship :")]
        public int Citizenship { get; set; }

        [Required(ErrorMessage = "Email adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 10)]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [Display(Name = "Mobile phone :")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please specify whether the individual is Contact person or not.")]
        public string IsContactPerson { get; set; }

        [Required(ErrorMessage = "Please specify whether the individual is Director person or not.")]
        public string IsDirector { get; set; }
        
        [Display(Name = "Director Type :")]
        public string DirectorType { get; set; }

        public static implicit operator List<object>(ContactPersonOrDirector v)
        {
            throw new NotImplementedException();
        }
    }

    public class DirectorAge : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ContactPersonOrDirector contactPersonOrDirector = (ContactPersonOrDirector)validationContext.ObjectInstance;

            if (contactPersonOrDirector.BirthDate == null)
                return new ValidationResult("Date of Birth is required.");

            TimeSpan age = contactPersonOrDirector.StartDate - contactPersonOrDirector.BirthDate;
            double preciseAge = (double)(age.Days / 365.25);

            return (preciseAge >= 16)
                ? ValidationResult.Success
                : new ValidationResult("The years between birth and start date should be 16 years and above.");
        }
    }


    public class DirectorStartDate : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            ContactPersonOrDirector contactPersonOrDirector = (ContactPersonOrDirector)validationContext.ObjectInstance;

            if (contactPersonOrDirector.BirthDate == null)
                return new ValidationResult("Date of Birth is required.");

            TimeSpan age = contactPersonOrDirector.StartDate - contactPersonOrDirector.BirthDate;
            double preciseAge = (double)(age.Days / 365.25);

            return (preciseAge >= 16)
                ? ValidationResult.Success
                : new ValidationResult("The years between birth and start date should be 16 years and above.");
        }
    }


    public class ContactPersonOrDirectorIdNumber : ValidationAttribute
    {
        private string mIdNumber;
        private string mErrorMessage;
        public string ErrorMsg
        {
            get { return mErrorMessage; }

        }

        public string NationalIdNumber
        {
            get { return mIdNumber; }
            set { mIdNumber = value; }
        }

        public string FormatedIdNumber(string IdNumber)
        {
            return (FormatId(IdNumber));
        }


        public string RemoveDashes(string IdNumber)
        {

            string NewIdNumber = "";
            //Loop through the Idnumber and remove dashes
            for (int i = 0; i < IdNumber.Length; i++)
            {
                if (IdNumber.Substring(i, 1) != "-")
                    NewIdNumber = NewIdNumber + IdNumber.Substring(i, 1);

            }
            return NewIdNumber;
        }
        public string NewIdNumber = "";
        public string FormatId(string IdNumber)
        {

            NewIdNumber = RemoveDashes(IdNumber);

            NewIdNumber = NewIdNumber.Substring(0, 2) + "-" + NewIdNumber.Substring(2, NewIdNumber.Length - 4) + NewIdNumber.Substring(NewIdNumber.Length - 2, 2);
            return NewIdNumber;
        }


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ContactPersonOrDirector contactPersonOrDirector = (ContactPersonOrDirector)validationContext.ObjectInstance;

            if (contactPersonOrDirector.Nationality == 1)
            {
                return (IsValidDIdNumber(contactPersonOrDirector.nationalIDNumber))
                    ? ValidationResult.Success
                    : new ValidationResult("In valid ID number format.");
            }
            else
            {
                return ValidationResult.Success;
            }


        }

        private Boolean IsValidDIdNumber(string IdNumber)
        {
            try
            {
                IdNumber = RemoveDashes(IdNumber).ToUpper();
                IdNumber = IdNumber.Trim();
                if (IdNumber == "")
                    throw new ApplicationException("National Id Number must be entered");


                //'Check id entered with correct length
                if (IdNumber.Length < 11)
                    throw new ApplicationException("National Id Number must be 11 Charaters or more in Length");



                // 'Check format and number of check letters
                int numchks = 0;
                foreach (char c in IdNumber)
                {
                    int n = (int)c;
                    if ((n < 48) || (n > 57))
                        numchks = numchks + 1;
                }
                //' Generate error if there is more than 1 nod digit

                if (numchks != 1)
                    throw new ApplicationException("National Id Number contains Zero or more than one check letters");


                // 'check position of check letter
                int SpecifiedCheckLetter = (int)Convert.ToChar(IdNumber.Substring(IdNumber.Length - 3, 1));

                if ((SpecifiedCheckLetter < 65) || (SpecifiedCheckLetter > 91))
                    throw new ApplicationException("The check letter is either not entered or is not placed  apporpriately");


                //'Verify Check Letter
                int BeforeCheckLetter = Convert.ToInt32(IdNumber.Substring(0, IdNumber.Length - 3));
                int h = BeforeCheckLetter % 23;
                Char CheckLetter = Convert.ToChar("ZABCDEFGHJKLMNPQRSTVWXY".Substring(BeforeCheckLetter % 23, 1));

                //Dim CheckLetter As String = Mid$("ZABCDEFGHJKLMNPQRSTVWXY", Val(Left$(IdNumber, Len(IdNumber) - 3)) Mod 23 + 1, 1)
                if (CheckLetter != (Char)SpecifiedCheckLetter)
                    throw new ApplicationException("Invalid Check letter must be specified as " + "...");

                return true;
            }
            catch (Exception ex)
            {
                mErrorMessage = ex.Message;
                return false;
            }
        }
    }

}
