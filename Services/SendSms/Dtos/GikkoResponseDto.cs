using System.Text.Json;

namespace Portal.Services.SendSms.Dtos;

public class GikkoResponseDto<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public T? ResponseBody { get; set; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }
}