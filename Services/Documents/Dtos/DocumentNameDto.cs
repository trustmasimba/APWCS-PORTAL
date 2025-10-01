namespace Portal.Services.Documents.Dtos
{
    public class DocumentNameDto
    {
        public string Condition { get; set; }
        public string GroupName { get; set; }
        public string OptionGroup { get; set; }
        public int TotalDocuments { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeDescription { get; set; }
    }
}