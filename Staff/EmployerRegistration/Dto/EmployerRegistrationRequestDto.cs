namespace Portal.Staff.EmployerRegistration.Dto
{
    public class EmployerRegistrationRequestDto
    {

        public string address { get; set; } = string.Empty;

        public string legalName { get; set; } = string.Empty;

        public string tradeName { get; set; } = string.Empty;

        public string ssrNumber { get; set; } = string.Empty;

        public string recordFound { get; set; } = string.Empty;

        public string emailAddress { get; set; } = string.Empty;

        public string accountNumber { get; set; } = string.Empty;

        public string cellPhoneNumber { get; set; } = string.Empty;


        public int businessPartnerNumber { get; set; }


        public string mainBusinessActivity { get; set; } = string.Empty;
    }
}