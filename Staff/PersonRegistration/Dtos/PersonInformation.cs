namespace Portal.Staff.PersonRegistration.Dtos
{
    public class PersonInformation
    {
        public int statusCode { get; set; }
        public string responseMessage { get; set; }
        public Personinfo[] personInfos { get; set; }
    }
}