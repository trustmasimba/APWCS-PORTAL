namespace Portal.EmployerAccident.Dtos
{
    public class RelatedToEmployerDto
    {
        public string ErrorMessage { get; set; }
        public string EmployeeIdNumber { get; set; }
        public bool IsRelatedToEmployer { get; set; }
        public string EmployerOrganisationName { get; set; }
    }
}