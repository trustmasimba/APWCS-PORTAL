namespace Portal.Services.GetEmployerClosingBalance.Dtos
{
    public class EmployerClearanceCertificateClosingBalanceResponseDto
    {
        public decimal CurrentMonthBalance { get; set; }
        public decimal LastMonthBalance { get; set; }
        public decimal OverallBalance { get; set; }
        public string Currency { get; set; }

    }
}