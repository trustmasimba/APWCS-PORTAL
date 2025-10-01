using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class EmployerNameAndSSR
    {
        [Key]
        public string SsrNumber { get; set; }
        public string TradeName { get; set; }
        public string CellNumber { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
