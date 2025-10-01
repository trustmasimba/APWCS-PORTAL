namespace Portal.EmploymentsConfirmation.Models
{
    public class EmploymentsConfirmationResult
    {

        public bool Success { get; set; }
        public int RowsAffected { get; set; }
        public long ErrorNumber { get; set; }
        public string? ErrorMessage { get; set; }
        public int ReturnValue { get; set; }
        public long? GeneratedReferenceNumber { get; set; }
    }
}
