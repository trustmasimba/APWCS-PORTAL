using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.EmployeeListing.Dtos
{
    public class GetActiveEmployeesViewModel
    {
        //[Required(ErrorMessage = "SSR Number is required")]
        public string SSRNumber { get; set; }

        //[Required(ErrorMessage = "Year is required")]
        public long BusinessPartnerNumber { get; set; }
    }
}
