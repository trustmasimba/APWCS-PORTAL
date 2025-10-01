using Newtonsoft.Json;

namespace Portal.E_Commerce.Dtos { 

public class PaymentStatusResponseDto
{
    public string Id { get; set; }
    public string Ndc { get; set; }
    public string Amount { get; set; }
    public string Currency { get; set; }
    public string Timestamp { get; set; }
    public string Descriptor { get; set; }
    public string BuildNumber { get; set; }
    public string PaymentType { get; set; }
    public string PaymentBrand { get; set; }
    
    public string RedirectUrl { get; set; }
    [JsonProperty("risk")] 
    public PaymentStatusRiskDto PaymentStatusRiskDto { get; set; }
    [JsonProperty("card")] 
    public PaymentStatusCardDto PaymentStatusCardDto { get; set; }
    [JsonProperty("result")] 
    public PaymentStatusResultDto PaymentStatusResultDto { get; set; }
    [JsonProperty("resultDetails")] 
    public PaymentStatusResultDetailsDto PaymentStatusResultDetailsDto { get; set; }
    [JsonProperty("customParameters")] 
    public PaymentStatusCustomParametersDto PaymentStatusCustomParametersDto { get; set; }
}
}