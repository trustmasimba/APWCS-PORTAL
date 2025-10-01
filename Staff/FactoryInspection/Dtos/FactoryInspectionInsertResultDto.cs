namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryInspectionInsertResultDto
    {
        public bool IsSuccess { get; set; }
        public int? InspectionId { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorNumber { get; set; }
    }
}
