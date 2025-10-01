using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Scheme
    {
        [Key]
        public string SchemeTypeCode { get; set; }
        public string SchemeTypeDescription { get; set; }
    }
}
