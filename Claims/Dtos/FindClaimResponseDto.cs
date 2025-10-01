using System.Collections.Generic;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Dtos
{
    /// <summary>
    ///     FindClaimsResponseDto class
    /// </summary>
    public class FindClaimResponseDto : ResponseDto
    {
        /// <summary>
        ///     List of PensionerPaymentResponseDtos
        /// </summary>
        public IEnumerable<ClaimsResponseDto> ClaimResponseDtos { get; set; }
    }
}