using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Gender
    {
        [Key]
        public string Code { get; set; }
        public string CodeDescription { get; set; }
    }
}
