using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Dtos
{
    /// <summary>
	/// InsertClaimHearResponseDto object
	/// </summary>
    public class InsertNonMemberClaimHeaderResponseDto : ResponseDto
    {
		public InsertNonMemberClaimHeaderResponse InsertNonMemberClaimHeaderResponse { get; set; }
	}
}
