using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Models
{
    public class CurrentEmployee
    {
        [Key]
        public string SSNNumber { get; set; }
        public string Surname { get; set; }
        public string Firstname { get; set; }
        public string IdNumber { get; set; }
        public string WorksNumber { get; set; }
        public string Sex { get; set; }
        public string BirthDate { get; set; }
        public string Fromdate { get; set; }
        public long RowNum { get; set; }
        public int TotalCount { get; set; }
    }
}
