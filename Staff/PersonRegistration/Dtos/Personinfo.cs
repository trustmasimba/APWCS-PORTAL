using System;

namespace Portal.Staff.PersonRegistration.Dtos
{
    public class Personinfo
    {
        public string idType { get; set; }
        public string idNumber { get; set; }
        public string title { get; set; }
        public string surname { get; set; }
        public string firstName { get; set; }
        public string ssnNumber { get; set; }
        public int businessPartnerNumber { get; set; }
        public string ssrNumber { get; set; }
        public string tradeName { get; set; }
        public DateTime fromDate { get; set; }
        public DateTime toDate { get; set; }
        public DateTime birthDate { get; set; }
        public string gender { get; set; }
        public DateTime deathDate { get; set; }
        public string personGUID { get; set; }
    }
}