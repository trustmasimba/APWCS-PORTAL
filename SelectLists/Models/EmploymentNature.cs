using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class EmploymentNature
    {
        [Key]
        public string NatureOfEmploymentCode { get; set; }

        public string NatureOfEmploymentDescription { get; set; }
    }
}
