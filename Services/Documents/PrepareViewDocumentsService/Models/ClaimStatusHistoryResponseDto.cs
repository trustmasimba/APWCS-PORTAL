using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ClaimStatusHistoryResponseDto : ResponseDto
    {
        // <summary>
        /// Claim Status History
        /// </summary>
        public IEnumerable<ClaimStatusHistoryDto> ClaimStatusHistory { get; set; }


        public string statusCode { get; set; }

        public string responseMessage { get; set; }
    }
}