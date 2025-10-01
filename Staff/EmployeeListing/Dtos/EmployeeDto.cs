using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.EmployeeListing.Dtos
{
    public class EmployeeDto
    {
        public string Sex { get; set; }
        public long RowNum { get; set; }
        public int TotalCount { get; set; }
        public string Surname { get; set; }
        public string FromDate { get; set; }
        public string IdNumber { get; set; }
        public string BirthDate { get; set; }
        public string Firstname { get; set; }
        public string SsnNumber { get; set; }
        public string WorksNumber { get; set; }

    }
}
