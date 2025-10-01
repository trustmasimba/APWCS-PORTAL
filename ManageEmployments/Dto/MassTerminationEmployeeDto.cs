using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Dto
{
    public class MassTerminationEmployeeDto
    {
        public string NationalIdNumber { get; set; }
        public string Nationality { get; set; }
        public string SSRNumber { get; set; }
        public string SSNNumber { get; set; }
        public string TerminationDate { get; set; }
        public string IsOK { get; set; }
        public string ErrMsg { get; set; }
        public string BatchNo { get; set; }
    }
}
