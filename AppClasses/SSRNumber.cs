using System;
using System.Linq;

namespace Portal.AppClasses
{
    public class SsrNumber
    {
        public string ErrorMessage { get; private set; }

        public bool IsValidSsr(string ssr)
        {
            try
            {
                if (ssr == "")
                    throw new ApplicationException("Social Security Registration Number must be entered");
                if (ssr.Length != 8)
                    throw new ApplicationException("SSR Number must be 8 characters in Length");

                int numberChecker = ssr.Select(c => (int)c).Count(n => n is < 48 or > 57);

                if (numberChecker != 1)
                {
                    const string errorMessage = "SSR Number contains Zero or more than one check letters";
                    throw new ApplicationException(errorMessage);
                }
                
                if (Convert.ToInt32(ssr[..7]) == 0)
                    throw new ApplicationException("Social Security Registration Number cannot be zeroes only");
                char checkLetter = Modulo23(ssr.ToUpper(), 9);

                if (Convert.ToChar(ssr.Substring(7, 1)) != checkLetter)
                {
                    string errorMessage = "Invalid SSR Number: Check letter must be specified as : " + checkLetter;
                    throw new ApplicationException(errorMessage);
                }
                return true;
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
                return false;
            }
        }
        
        public char Modulo23(string strNumber, int intDigits)
        {
            int i;
            int lngNumber = 0;
            strNumber = "0" + strNumber;
            for (i = 1; i < strNumber.Length - 1; i++)
                lngNumber = lngNumber - ((i - intDigits) * Convert.ToInt32(strNumber.Substring(i, 1)));
            int intCode = ((lngNumber - 1) % 23);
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
            return (char)chk;
        }
    }
}
