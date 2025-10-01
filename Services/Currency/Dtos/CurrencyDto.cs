using System.ComponentModel.DataAnnotations;
using System;

namespace Portal.Services.Currency.Dtos
{
    public class CurrencyDto
    {
        //public string Code { get; set; }
        //public string CodeDescription { get; set; }

        [Key]
        public int EntryNo { get; set; }
        public string Code { get; set; }
        public string CodeDescription { get; set; }

        public string CurrencyName { get; set; }

        public decimal Rate { get; set; }

        public bool ActiveStatus { get; set; }

        public bool IsBaseCurrency { get; set; }

        public DateTime? DateCaptured { get; set; }

        public string CapturedBy { get; set; }

        public string LastUpdatedBy { get; set; }

        public DateTime? DateLastUpdated { get; set; }
    }
}