using System.Text.Json;

namespace Portal.Services.SendSms.Dtos;

public class ResponseDto<T>
{
    /// <summary>
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// </summary>
    public T? ResponseBody { get; set; }

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }
}