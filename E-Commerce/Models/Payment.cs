using System.ComponentModel.DataAnnotations;

namespace Portal.E_Commerce.Models
{
    public class Payment
    {
        public int ValueDate { get; set; }
        public int DateCreated { get; set; }
        public string Currency { get; set; }
        [Key]
        public string SSRNumber { get; set; }
        public string Reference { get; set; }
        public string TradeName { get; set; }
        public string LotNumber { get; set; } // <= SourceBankName
        public decimal TotalPaid { get; set; }
        public string BankNumber { get; set; } // <= DestinationBankName
        public long ReceiptNumber { get; set; }
        public string BankAccount { get; set; } // <= DestinationBankAccountNumber
        public string TimeCreated { get; set; }
        public decimal POBSAmount { get; set; }
        public decimal APWCSAmount { get; set; }
        public int POBSContractAccount { get; set; }
        public int APWCSContractAccount { get; set; }
        public string UploadBatchNumber { get; set; } // <= SourceBankAccountNumber
    }
}