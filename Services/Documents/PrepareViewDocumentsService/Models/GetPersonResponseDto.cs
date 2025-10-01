namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    /// <summary>
    ///     EditablePersonResponseDto object
    /// </summary>
    public class GetPersonResponseDto
    {
        /// <summary>
        ///     Status code
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        ///     Response message
        /// </summary>
        public string ResponseMessage { get; set; }

        /// <summary>
        ///     Found person object
        /// </summary>
        public PersonDto PersonDto { get; set; }
    }
}