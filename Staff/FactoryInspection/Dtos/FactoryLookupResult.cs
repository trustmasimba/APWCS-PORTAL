namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryLookupResult
    {
        public string FactoryName { get; set; }
        public string Address { get; set; }
        public string TradingStatus { get; set; }
        public int? RegistrationYear { get; set; }
        public string FactoryCertificateNumber { get; set; }
        public long? BusinessPartnerNumber { get; set; }
        public int? RowsAffected { get; set; }
        public int? ErrorNumber { get; set; }
        public string ErrorMessage { get; set; }
    }
}
