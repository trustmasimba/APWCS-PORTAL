using System;

namespace Portal.AppClasses
{

    public class SSNNumber
    {
        private string mErrorMessage;
        public string ErrorMessage
        {
            get { return mErrorMessage; }
        }

        public Boolean IsValidSsn(string SSN)
        {
            try
            {
                SSN = SSN.ToUpper();
                if (SSN == "")
                    throw new ApplicationException("Social Security Number must be entered");
                if (SSN.Length != 8)
                    throw new ApplicationException("Social Security Number must be 8 characters in Length");

                int numchks = 0;
                foreach (char c in SSN)
                {
                    int n = (int)c;
                    if ((n < 48) || (n > 57))
                        numchks = numchks + 1;
                }
                //' Generate error if there is more than 1 nod digit

                if (numchks != 1)
                    throw new ApplicationException("Social Security Number contains Zero or more than one check letters");
                if (Convert.ToInt32(SSN.Substring(0, 7)) == 0)
                    throw new ApplicationException("Social Security Number cannot be zeroes only");
                Char CheckLetter = Modulo23(SSN.ToUpper(), 9);

                if ((int)Convert.ToChar(SSN.Substring(7, 1)) != (int)CheckLetter)
                    throw new ApplicationException("Invalid Social Security Number : Check letter must be specified as : " + CheckLetter);
                return true;
            }
            catch (Exception ex)
            {
                mErrorMessage = ex.Message;
                return false;
            }

        }
        public Char Modulo23(string strNumber, int intDigits)
        {
            int intCode;
            int i;
            int lngNumber = 0;
            strNumber = "0" + strNumber;
            for (i = 1; i < strNumber.Length - 1; i++)
                lngNumber = lngNumber - ((i - intDigits) * Convert.ToInt32(strNumber.Substring(i, 1)));
            intCode = ((lngNumber - 1) % 23);
            int chk = 65 + intCode;

            switch (chk)
            {
                case 73:
                    chk = 88;
                    break;
                case 79:
                    chk = 89;
                    break;
                case 85:
                    chk = 90;
                    break;
                default:
                    break;
            }
            return (Char)chk;
        }
    }

}
