using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class FindClaimsResponseDto
    {
        /// <summary>
        ///     List of ClaimResponseDtos
        /// </summary>
        public IEnumerable<ClaimResponseDto> ClaimResponseDtos { get; set; }

        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
    }
}