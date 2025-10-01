using Portal.SelectLists.Models;

namespace Portal.E_Commerce.Dtos { 

    public class PaymentDisplayResponseDto
    {
        public string Currency { get; set; }
        public string SsrNumber { get; set; }
        public string PobsAmount { get; set; }
        public string ApwcsAmount { get; set; }
        public string TotalAmount { get; set; }
        public string MessageCode { get; set; }
        public string ReferenceNumber { get; set; }
    }
}