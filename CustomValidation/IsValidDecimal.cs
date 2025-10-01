using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.CustomValidation
{
    public class IsValidDecimal : ValidationAttribute
    {
        public override bool IsValid(object value)
        {

            decimal number;

            return decimal.TryParse(value.ToString(), out number);


        }
    }
}