using Newtonsoft.Json;

namespace Portal.Services.SendSms.Dtos;

public class GikkoSuccessResponse
{
    [JsonProperty("bulkId")] public string? BulkId { get; set; }

    [JsonProperty("messages")] public object? GikkoSuccessResponseMessages { get; set; }
}