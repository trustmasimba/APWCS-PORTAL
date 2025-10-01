namespace Portal.Staff.EmployerRegistration.Dto
{
    public class FbcemployerResponsedetailsdto
    {
        public int statusCode { get; set; }
        public string responseMessage { get; set; }
        public Fbcemployerdetailsdto[] fbcEmployerDetailsDtos { get; set; }
    }
}