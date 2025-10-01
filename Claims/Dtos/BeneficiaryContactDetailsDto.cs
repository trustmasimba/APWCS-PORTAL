namespace Portal.Claims.Dtos
{
    public class BeneficiaryContactDetailsDto
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string TownCode { get; set; }
        public string CountryCode { get; set; }
        public string PostalAddress1 { get; set; }
        public string PostalAddress2 { get; set; }
        public string PostalTownCode { get; set; }
        public string PostalCountryCode { get; set; }
        public string ZoneCode { get; set; } = string.Empty;
        public string Address3 { get; set; } = string.Empty;
        public string Address4 { get; set; } = string.Empty;
        public string RegionCode { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;    
        public string EmailAddress { get; set; } = string.Empty;
        public string PostalAddress3 { get; set; } = string.Empty;
        public string PostalAddress4 { get; set; } = string.Empty;
        public string TelephoneNumber { get; set; } = string.Empty;
        public string PostalRegionCode { get; set; } = string.Empty;
    }
}