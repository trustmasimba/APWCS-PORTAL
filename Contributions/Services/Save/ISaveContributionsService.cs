using Portal.Contributions.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Services.Save
{
    public interface ISaveContributionsService
    {
        Task<StatusResponse> SaveContributionAsync(P4 p4, string userName, string creationSource);
        Task<bool> AttachFileAsync(AttachmentDto attachmentDto, string batchNumber, string officeCode, string regionCode, string userName);
        Task<bool> SaveContributionSubmission(long EmployerBP, string SSRNumber, string Period, DateTime DateUploaded,
                                                            string User_name, string UploadStatus, string UploadComment, int NumberOfRows);
    }
}
