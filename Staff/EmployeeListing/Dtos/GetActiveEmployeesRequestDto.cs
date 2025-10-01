using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.EmployeeListing.Dtos
{
    public class GetActiveEmployeesRequestDto
    {
        public string Search { get; set; }
        public int SortColumn { get; set; }
        public string SsrNumber { get; set; }
        public string SortDirection { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
