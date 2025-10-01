using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Benefits.Dtos
{
    public class BenefitRequestDto
    {
        public long BeneficiaryBP { get; set; }

        [Required] 
        public string CauseOfClaim { get; set; }

        public string Relationship { get; set; }
        public DateTime DateOfBirth { get; set; }

        [Required] 
        public DateTime DateOfEvent { get; set; }

        public long PrincipalMemberBP { get; set; }
        public long ContributionPeriod { get; set; }
        public long NatureOfEmployment { get; set; }
    }
}