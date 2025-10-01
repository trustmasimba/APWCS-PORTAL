namespace Portal.E_Commerce.Dtos {

public class PaymentStatusCardDto
{
    public string Bin { get; set; }
    public string Holder { get; set; }
    public string ExpiryYear { get; set; }
    public string Last4Digits { get; set; }
    public string ExpiryMonth { get; set; }
    }
}