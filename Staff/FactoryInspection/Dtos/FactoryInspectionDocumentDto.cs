using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryInspectionDocumentDto
    {
        public int FileID { get; set; }
        public string DocumentName { get; set; } = "";
        public string FileName { get; set; } = "";
        public string FileExtension { get; set; } = "";
        public DateTime DateUploaded { get; set; }
        public string UserName { get; set; } = "";
        public long FileSize { get; set; }
    }
}
