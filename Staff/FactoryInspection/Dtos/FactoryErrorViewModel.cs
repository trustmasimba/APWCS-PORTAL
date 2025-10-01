namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
