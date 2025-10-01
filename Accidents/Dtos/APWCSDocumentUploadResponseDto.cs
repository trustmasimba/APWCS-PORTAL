namespace Portal.Accidents.Dtos
{
    public class APWCSDocumentUploadResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FilePath { get; set; }
        public string DocumentId { get; set; }
    }
}
