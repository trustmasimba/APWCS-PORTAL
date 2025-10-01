using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class DeclarationValidationResponse
    {
        public string HasErrors { get; set; }
        public string ErrorList { get; set; }
    }
}
