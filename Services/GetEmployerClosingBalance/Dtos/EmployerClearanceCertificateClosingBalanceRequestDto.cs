using System;

namespace Portal.Services.GetEmployerClosingBalance.Dtos
{
    public class EmployerClearanceCertificateClosingBalanceRequestDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string SchemeType { get; set; }
        public string Currency { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}

