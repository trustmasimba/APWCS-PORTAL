namespace Portal.E_Commerce.Dtos { 

public class PaymentStatusResultDetailsDto
{
    public string ConnectorTxID1 { get; set; }
    public string AcquirerResponse { get; set; }
    public string AcquirerTimestamp { get; set; }
    public string ExtendedDescription { get; set; }
}
}