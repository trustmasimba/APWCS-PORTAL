using System;

namespace Portal.Accidents.Dtos
{
    public class AccidentDto
    {
        public long? ContributorBP { get; set; }
        public string IDNumber { get; set; }
        public long? EmployerBP { get; set; }
        public string SSRNumber { get; set; }
        public string EcNumber { get; set; }
        public string TradeName { get; set; }
        public string IndustryCode { get; set; }
        public string ClaimNumber { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string StatusCode { get; set; }
        public string PensionNumber { get; set; }
        public DateTime AccidentDate { get; set; }
        public TimeSpan? AccidentTime { get; set; }
        
        public DateTime ReportingDateOfAccident { get; set; }

        public decimal PercentageDisability { get; set; }
        
        public string PlaceOfOccurance { get; set; }
        public string PlaceOfOccuranceDescription { get; set; }

        public string Currency { get; set; }

        public decimal Salary { get; set; }

        public decimal Rate { get; set; }
        
        public decimal BaseSalary { get; set; }

        public string Region { get; set; }
        
        public DateTime? DateCaptured { get; set; }
        
        public string MaritalStatus { get; set; }

        public string OccupationDescription { get; set; }
        
        public string ActivityOfWorkmanDescription { get; set; }
        public string AccidentStatusDescription { get; set; }
        
        public string AgencyOfAccidentDescription { get; set; }

        public string UnsafeFactorDescription { get; set; }

        public string BodyPartInjuredDescription { get; set; }

        public string NatureOfInjuryDescription { get; set; }

        public string TypeOfAccidentDescription { get; set; }
        
        public string InsuranceStatus { get; set; }

        public string ThirdPartStatus { get; set; }

        public DateTime? DateOfReview { get; set; }

        public string CapturedBy { get; set; }
        
        public DateTime? AccidentSeq { get; set; }
        public string claimStatus { get; set; }
    }
}