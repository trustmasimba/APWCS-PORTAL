using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Ministry
    {
        [Key]
        public string GovernmentMinistryCode { get; set; }

        public string GovernmentMinistryDescription { get; set; }


    }
}
