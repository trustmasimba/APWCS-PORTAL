using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Industry
    {
        [Key]
        public string IndustryCode { get; set; }
        public string IndustryName { get; set; }

    }
}
