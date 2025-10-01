using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.CustomValidation;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployerRegistration
    {
        [Key]
        [Display(Name = "Employer Type:")]
        [Required(ErrorMessage = "Employer Type is required")]
        public string EmployerType { get; set; }
        //public string SSN { get; set; }

        [Display(Name = "Legal Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Required(ErrorMessage = "Legal Name is required")]
        public string LegalName { get; set; }

        [Display(Name = "Trade Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Required(ErrorMessage = "Trade Name is required")]
        public string TradeName { get; set; }

        [Display(Name = "Main Activity : ")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Required(ErrorMessage = "Main Activity is required")]
        public string MainBusinessActivity { get; set; }

        [Required(ErrorMessage = "Commencement Date is required")]
        [IsNotGreaterThanNow]
        [Display(Name = "Start Date :")]
        [DataType(DataType.Date)]
        public DateTime CommencementDate { get; set; } = DateTime.Today;


        [Display(Name = "Registration Date :")]
        // [Required(ErrorMessage = "Registration Date is required")]
        //[IsNotGreaterThanNow]
        //[DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Industry Code :")]
        [Required(ErrorMessage = "Industry Code is required")]
        public string IndustryCode { get; set; }

        [Display(Name = "Company Type :")]
        [Required(ErrorMessage = "Company Type is required")]
        public string CompanyType { get; set; }

        public string VoluntarySSN { get; set; }


        [Required(ErrorMessage = "Company Type is required")]
        [Display(Name = "APWCS Employer : ")]
        public string WCIFEmployer { get; set; }

        [Display(Name = "Insurable Earnings - POBS")]
        [Required(ErrorMessage = "Insurable Earnings - POBS is required.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Insurable Earnings - POBS with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Insurable Earnings Amount.")]
        public decimal NPSInsurableEarnings { get; set; }

        [Display(Name = "Total Wage Bill - APWCS :")]
        [Required(ErrorMessage = "Total Wage Bill - APWCS is required.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Total Wage Bill - APWCS with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Total Wage Bill Amount.")]
        public decimal WCIFWageBill { get; set; }

        [Display(Name = "Activity Status: ")]
        //[Required(ErrorMessage = "Activity Status is required")]
        public string ActivityStatus { get; set; }

        [Display(Name = "Scheme: ")]
        //[Required(ErrorMessage = "Scheme is required")]
        public string SchemeType { get; set; }


        [Display(Name = "Total No. Workers POBS:")]
        [Required(ErrorMessage = "Total No. Workers POBS is required.")]
        public int TotalNPSEmployees { get; set; }

        [Display(Name = "Total No. Workers APWCS :")]
        [Required(ErrorMessage = "Total No. Workers APWCS is required.")]
        public int TotalWCIFEmployees { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Physical Address:")]
        public string Address1 { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        public string Address2 { get; set; }

        public string Address3 { get; set; }
        public string Address4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public int? TownCode { get; set; }

        [Display(Name = "Region :")] public string RegionName { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
        public string PostalAddress1 { get; set; }

        [Required(ErrorMessage = "Postal Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        public string PostalAddress2 { get; set; }

        public string PostalAddress3 { get; set; }
        public string PostalAddress4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public int? PostalTownCode { get; set; }

        [Display(Name = "Region :")] public string PostalRegion { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string PostalCountry { get; set; }

        [Display(Name = "Gender :")]
        [Required(ErrorMessage = "Gender is required")]
        public string Sex { get; set; }

        [Display(Name = "Title :")]
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }


        [Display(Name = "Marital Status")]
        [Required(ErrorMessage = "Marital Status is required")]
        public int? MaritalStatusCode { get; set; }

        [Display(Name = "Citizenship")]
        [Required(ErrorMessage = "Citizenship is required")]
        public int? CitizenshipCode { get; set; }


        [Display(Name = "Date of Birth :")]
        [Required(ErrorMessage = "Date of birth is required")]
        [IsNotGreaterThanNow]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Display(Name = "ID Type :")]
        //[Required(ErrorMessage = "ID Type is required")]
        public string IDType { get; set; }


        [StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 10)]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [Display(Name = "Mobile phone :")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$",
            ErrorMessage = "Not a valid phone number")]
        public string MobilePhone { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Telephone Number :")]
        public string TelephoneNumber { get; set; }

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [Display(Name = "Website :")]
        [DataType(DataType.Url, ErrorMessage = "The website url entered is not a valid url")]
        [StringLength(80, ErrorMessage = "The Website Url cannot exceed 80 characters")]
        public string Website { get; set; }


        [Display(Name = "Bank Name :")]
        [Required(ErrorMessage = "Bank Name is required")]
        public string BankName { get; set; }

        [Display(Name = "Branch")]
        [Required(ErrorMessage = "Branch is required")]
        public string BranchCode { get; set; }

        [Display(Name = "Account Number")]
        [Required(ErrorMessage = "Account Number is required")]
        public string AccountNumber { get; set; }

        [Required(ErrorMessage = "Please upload company registration documents files.")]
        [DataType(DataType.Upload)]
        [MaxFileSize(2 * 1024)]
        [AllowedExtensions(new[] { ".pdf", ".PDF" })]
        public List<IFormFile> FileUploads { set; get; }


        [Required(ErrorMessage = "First Name is required")]
        [RegularExpression(@"^[a-zA-Z .'-]{1,100}$",
            ErrorMessage = "First Name should contain alphabetic charachers only.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "First Name :")]
        public string ContactFirstName { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [RegularExpression(@"^[a-zA-Z ,.'-]{1,100}$",
            ErrorMessage = "Surname should contain alphabetic charachers only.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "Surname :")]
        public string ContactSurname { get; set; }

        [Required(ErrorMessage = "ID Number is required")]
        [IdNumberER]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string ContactIDNumber { get; set; }

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string ContactEmailAddress { get; set; }

        //[Required(ErrorMessage = "Mobile Phone is required")]
        //[StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        //[Display(Name = "Mobile phone :")]
        [StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 10)]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [Display(Name = "Mobile phone :")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$",
            ErrorMessage = "Not a valid phone number")]
        public string ContactMobilePhone { get; set; }

        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationality :")]
        public int? NationalityCode { get; set; }

        public SelectList NationalitySelectList { get; set; }

        //director
        public string DirectorSSN { get; set; }

        [Required(ErrorMessage = "Director's ID Number is required")]
        [DirectorIdNumber]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string DirectorIDNumber { get; set; }

        [Required(ErrorMessage = "Director's title is required")]
        [Display(Name = "Title :")]
        public string DirectorTitle { get; set; }

        [Required(ErrorMessage = "Director's first name is required")]
        [RegularExpression(@"^[a-zA-Z .'-]{1,100}$",
            ErrorMessage = "First Name should contain alphabetic charachers only.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "First Name :")]
        public string DirectorFirstName { get; set; }

        [Required(ErrorMessage = "Director's surname is required")]
        [RegularExpression(@"^[a-zA-Z ,.'-]{1,100}$",
            ErrorMessage = "Surname should contain alphabetic charachers only.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "Surname :")]
        public string DirectorSurname { get; set; }

        [Required(ErrorMessage = "Director's gender is required")]
        [Display(Name = "Gender :")]
        public string DirectorSex { get; set; }

        [IsNotGreaterThanNow] [DirectorAge] public DateTime DirectorDateOfBirth { get; set; }

        [Required(ErrorMessage = "Director's marital status is required")]
        [Display(Name = "Marital Status :")]
        public int DirectorMaritalStatusCode { get; set; }

        [DirectorIsLessThanCompanyCommencementDate]
        public DateTime DirectorStartDate { get; set; }

        [Required(ErrorMessage = "Director's nationality is required")]
        [Display(Name = "Nationality :")]
        public int DirectorNationalityCode { get; set; }

        [Required(ErrorMessage = "Director's citizenship is required")]
        [Display(Name = "Cirizenship :")]
        public int DirectorCitizenshipCode { get; set; }

        [Required(ErrorMessage = "Director's email adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string DirectorEmailAddress { get; set; }

        //[Required(ErrorMessage = "Director's mobile phone is required")]
        //[StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        //[Display(Name = "Mobile phone :")]
        [StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 10)]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [Display(Name = "Mobile phone :")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$",
            ErrorMessage = "Not a valid phone number")]
        public string DirectorPhoneNumber { get; set; }

        [Required(ErrorMessage = "Director Type is required")]
        [Display(Name = "Director Type :")]
        public string DirectorType { get; set; }
    }

    public class DirectorAge : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            EmployerRegistration employerRegistration = (EmployerRegistration)validationContext.ObjectInstance;

            if (employerRegistration.DirectorDateOfBirth == null)
                return new ValidationResult("Date of Birth is required.");

            TimeSpan age = employerRegistration.DirectorStartDate - employerRegistration.DirectorDateOfBirth;
            double preciseAge = age.Days / 365.25;

            return preciseAge >= 16
                ? ValidationResult.Success
                : new ValidationResult("Director should be between 16 and 65 years.");
        }
    }

    public class DirectorIsLessThanCompanyCommencementDate : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            EmployerRegistration employerRegistration = (EmployerRegistration)validationContext.ObjectInstance;

            if (employerRegistration.DirectorStartDate == null)
                return new ValidationResult("Start Date is required.");

            if (employerRegistration.CommencementDate == null)
                employerRegistration.CommencementDate = DateTime.Now.AddDays(1);

            return employerRegistration.DirectorStartDate >= employerRegistration.CommencementDate
                ? ValidationResult.Success
                : new ValidationResult("Director start date cannot be less that Employer commencement date.");
        }
    }

    public class DirectorIdNumber : ValidationAttribute
    {
        public string NewIdNumber = "";

        public string ErrorMsg { get; private set; }

        public string NationalIdNumber { get; set; }

        public string FormatedIdNumber(string IdNumber)
        {
            return FormatId(IdNumber);
        }


        public string RemoveDashes(string IdNumber)
        {
            string NewIdNumber = "";
            //Loop through the Idnumber and remove dashes
            for (int i = 0; i < IdNumber.Length; i++)
                if (IdNumber.Substring(i, 1) != "-")
                    NewIdNumber = NewIdNumber + IdNumber.Substring(i, 1);
            return NewIdNumber;
        }

        public string FormatId(string IdNumber)
        {
            NewIdNumber = RemoveDashes(IdNumber);

            NewIdNumber = NewIdNumber.Substring(0, 2) + "-" + NewIdNumber.Substring(2, NewIdNumber.Length - 4) +
                          NewIdNumber.Substring(NewIdNumber.Length - 2, 2);
            return NewIdNumber;
        }


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            EmployerRegistration director = (EmployerRegistration)validationContext.ObjectInstance;

            if (director.DirectorNationalityCode == 1)
                return IsValidDIdNumber(director.DirectorIDNumber)
                    ? ValidationResult.Success
                    : new ValidationResult("In valid ID number format.");
            return ValidationResult.Success;
        }

        private bool IsValidDIdNumber(string IdNumber)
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
                    int n = c;
                    if (n < 48 || n > 57)
                        numchks = numchks + 1;
                }
                //' Generate error if there is more than 1 nod digit

                if (numchks != 1)
                    throw new ApplicationException("National Id Number contains Zero or more than one check letters");


                // 'check position of check letter
                int SpecifiedCheckLetter = Convert.ToChar(IdNumber.Substring(IdNumber.Length - 3, 1));

                if (SpecifiedCheckLetter < 65 || SpecifiedCheckLetter > 91)
                    throw new ApplicationException(
                        "The check letter is either not entered or is not placed  apporpriately");


                //'Verify Check Letter
                int BeforeCheckLetter = Convert.ToInt32(IdNumber.Substring(0, IdNumber.Length - 3));
                int h = BeforeCheckLetter % 23;
                char CheckLetter = Convert.ToChar("ZABCDEFGHJKLMNPQRSTVWXY".Substring(BeforeCheckLetter % 23, 1));

                //Dim CheckLetter As String = Mid$("ZABCDEFGHJKLMNPQRSTVWXY", Val(Left$(IdNumber, Len(IdNumber) - 3)) Mod 23 + 1, 1)
                if (CheckLetter != (char)SpecifiedCheckLetter)
                    throw new ApplicationException("Invalid Check letter must be specified as " + "...");

                return true;
            }
            catch (Exception ex)
            {
                ErrorMsg = ex.Message;
                return false;
            }
        }
    }
}