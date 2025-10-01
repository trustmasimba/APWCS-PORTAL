using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryInspectionDocumentInfoDto
    {
        public int DocumentId { get; set; }
        public int? InspectionId { get; set; }
        public string DocumentName { get; set; } = "";
        public string OriginalFileName { get; set; } = "";
        public long FileSize { get; set; }
        public string FileExtension { get; set; } = "";
        public string ContentType { get; set; } = "";
        public string DocumentType { get; set; } = "";
        public string DocumentCategory { get; set; } = "";
        public string DocumentStatus { get; set; } = "";
        public bool IsVerified { get; set; }
        public string VerifiedBy { get; set; } = "";
        public DateTime? DateVerified { get; set; }
        public string UploadedBy { get; set; } = "";
        public DateTime DateUploaded { get; set; }
        public string FileSizeFormatted { get; set; } = "";
        public string Tags { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}
