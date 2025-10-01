using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Models
{
    public class EmployerDocument
    {
        public string Condition { get; set; }
        public string GroupName { get; set; }
        public string OptionGroup { get; set; }
        public int TotalDocuments { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeDescription { get; set; }
    }
}
