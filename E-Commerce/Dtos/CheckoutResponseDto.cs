using Newtonsoft.Json;

namespace Portal.E_Commerce.Dtos
{

    public class CheckoutResponseDto
    {
        public string Id { get; set; }
        public string? Ndc { get; set; }
        public string? Timestamp { get; set; }
        public string? ReturnUrl { get; set; }
        public string? BuildNumber { get; set; }
        [JsonProperty("result")]
        public CheckoutResultDto? CheckoutResultDto { get; set; }
    }
}