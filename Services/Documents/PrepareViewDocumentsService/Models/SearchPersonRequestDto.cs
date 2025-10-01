namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    /// <summary>
    ///     FindPersonRequestDto class
    /// </summary>
    public class SearchPersonRequestDto
    {
        /// <summary>
        ///     Person's ID number
        /// </summary>
        public string IdNumber { get; set; } = string.Empty;

        /// <summary>
        ///     Person's bpNumber
        /// </summary>
        public string BusinessPartnerNumber { get; set; } = string.Empty;
        //public string BpNumber { get; set; } = string.Empty;

        /// <summary>
        ///     Person's ssnNumber
        /// </summary>
        public string SsnNumber { get; set; } = string.Empty;

        /// <summary>
        ///     Member's SsnNumber
        /// </summary>
        public string MemberSsnNumber { get; set; } = string.Empty;

        /// <summary>
        ///     Dependant's SsnNumber
        /// </summary>
        public string DependantSsnNumber { get; set; } = string.Empty;
    }
}