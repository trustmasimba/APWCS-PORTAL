namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    /// <summary>
    ///     FindPersonRequestDto class
    /// </summary>
    public class SearchPersonByNamesDto
    {
        public string surname { get; set; } = string.Empty;

        public string firstname { get; set; } = string.Empty;

        public long businessPartnerNumber { get; set; }

        public string ssnNumber { get; set; } = string.Empty;

        public string idNumber { get; set; } = string.Empty;

        public string claimNumber { get; set; } = string.Empty;

        public string worksNumber { get; set; } = string.Empty;

        public string address { get; set; } = string.Empty;

        public string cellPhoneNumber { get; set; } = string.Empty;

        public string accountNumber { get; set; } = string.Empty;

        public string dateOfBirth { get; set; }

        public string pensionNumber { get; set; } = string.Empty;
    }
}