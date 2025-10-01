using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Title
    {
        [Key]
        public string TitleCode { get; set;  }

        public string TitleDescription { get; set; }
    }
}
