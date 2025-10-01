using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;


namespace Portal.CustomValidation
{
    public class IdNumberER : ValidationAttribute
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
            var person = (EmployerRegistration)validationContext.ObjectInstance;

            if (person.NationalityCode == 1)
            {
                return (IsValidIdNumber(person.ContactIDNumber))
                    ? ValidationResult.Success
                    : new ValidationResult("In valid ID number format.");
            }
            else
            {
                return ValidationResult.Success;
            }
            
               
        }

        public Boolean IsValidIdNumber(string IdNumber)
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

