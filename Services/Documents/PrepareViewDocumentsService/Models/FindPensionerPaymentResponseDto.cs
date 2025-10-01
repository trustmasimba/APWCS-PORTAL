using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class FindPensionerPaymentResponseDto
    {
	    /// <summary>
	    ///     Status code
	    /// </summary>
	    public int statusCode { get; set; }

	    /// <summary>
	    ///     Response message
	    /// </summary>
	    public string responseMessage { get; set; }

        public ClaimResponseDto ClaimResponseDto { get; set; }

        /// <summary>
        ///     A list of PensionerPaymentResponseDtos
        /// </summary>
        public IEnumerable<PensionerPaymentResponseDto> PensionerPaymentResponseDtos { get; set; }
    }
}