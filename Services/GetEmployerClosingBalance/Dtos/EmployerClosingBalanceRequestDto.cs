using System;

namespace Portal.Services.GetEmployerClosingBalance.Dtos
{
    public class EmployerClosingBalanceRequestDto
    {
        public DateTime EndDate { get; set; }
        public string SchemeType { get; set; }
        public string ToCurrency { get; set; }
        public DateTime StartDate { get; set; }
        public string BaseCurrency { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}