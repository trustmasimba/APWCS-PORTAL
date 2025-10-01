using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Country
    {
        [Key]
        public string Code { get; set; }

        public string Description { get; set; }
    }
}
