namespace Portal.E_Commerce.Dtos { 

public class ECommerceApiSettings
{
    public string Url { get; set; }
    public string BaseUrl { get; set; }
    public string TestMode { get; set; }
    public string EntityId { get; set; }
    public string BearerToken { get; set; }
    public string PaymentType { get; set; }
    public string PaymentBrand { get; set; }
    public string AccountNumber { get; set; }
}
}