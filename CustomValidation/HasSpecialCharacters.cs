using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Portal.CustomValidation
{
    public class HasSpecialCharacters: ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            int count = 0;
            string mystring = Convert.ToString(value);
            if (Regex.Matches(mystring, "'").Count > 1) count = Regex.Matches(mystring, "'").Count;
            return count <= 1;
        }
    }
}
 