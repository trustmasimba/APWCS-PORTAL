using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Dto
{
    public class AddEmployeeResult
    {
        public string BusinessPartnerNumber { get; set; }
        public string SSN { get; set; }
        public string IDnumber { get; set; }
        public Int32? RowsAffected { get; set; }
        public string ErrorMessage { get; set; }
    } 
}
