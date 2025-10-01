using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Dto
{
    public class updateEmployeeResult
    {
        public Int64? BusinessPartnerNumber { get; set; }
        public string SSNNumber { get; set; }
        public Int32? RowsAffected { get; set; }
        public string ErrorMessage { get; set; }
    } 
}
