using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Regions
    {

        [Key]
        public string code { get; set; }

        public string codeDescription { get; set; }
    }
}
