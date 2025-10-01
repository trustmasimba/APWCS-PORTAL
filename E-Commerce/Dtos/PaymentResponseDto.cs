using System;

namespace Portal.E_Commerce.Dtos
{
    public class PaymentResponseDto
    {
        public string TradeName { get; set; }
        public string Reference { get; set; }
        public string SsrNumber { get; set; }
        public int ResponseCode { get; set; }
        public decimal PobsAmount { get; set; }
        public long ReceiptNumber { get; set; }
        public decimal ApwcsAmount { get; set; }
        public DateTime DateCreated { get; set; }
        public string ResponseMessage { get; set; }
    }
}    
