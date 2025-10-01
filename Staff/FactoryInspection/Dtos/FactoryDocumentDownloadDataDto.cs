using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryDocumentDownloadDataDto
    {
        public int DocumentId { get; set; }
        public string DocumentName { get; set; } = "";
        public string OriginalFileName { get; set; } = "";
        public byte[] FileContent { get; set; }
        public long FileSize { get; set; }
        public string FileExtension { get; set; } = "";
        public string ContentType { get; set; } = "";
        public DateTime DateUploaded { get; set; }
    }
}
