using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class EmployerType
    {
        [Key]
        public string EmployerTypeCode { get; set; }
        public string EmployerTypeDescription { get; set; }
    }
}
