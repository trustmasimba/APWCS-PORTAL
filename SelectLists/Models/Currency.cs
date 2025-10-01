using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Currency
    {
        [Key]
        public int EntryNo { get; set; }
        public string CurrencyName { get; set; }
    }
}
