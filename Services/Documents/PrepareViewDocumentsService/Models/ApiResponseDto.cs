namespace Portal.Services.Documents.PrepareViewDocumentsService.Models;

public class ApiResponseDto<T>
{
    public T Data { get; set; }
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string ResponseMessage { get; set; }
}