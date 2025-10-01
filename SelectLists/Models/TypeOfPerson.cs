using System.ComponentModel.DataAnnotations;

namespace Portal.Models
{
    public class TypeOfPerson
    {
        [Key]
        public string PersonTypeCode { get; set; }
        public string PersonTypeDescription { get; set; }
    }
}
