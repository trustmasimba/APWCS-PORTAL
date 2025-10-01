using System;
using System.Collections.Generic;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Dtos
{
    public class NonMemberClaimHeaderRequestDto
    {
		public long ContributorBpNumber { get; set; }
		public int ReasonForClaimCode { get; set; }
		public string ContributorIdNumber { get; set; }
		public string PayeeIdNumber { get; set; }
		public string SchemeType { get; set; }
		public int ClaimSeq { get; set;  }
		public string ClaimType { get; set; }
		public long ClaimantBPNumber { get; set; } // TODO: to discuss
		public int WCIF14Reference { get; set; }  // TODO: to discuss
		public DateTime DateReceived { get; set; }
		public DateTime EffectiveDate { get; set; } // TODO: Assign the same value as dateOfEvent
		public DateTime StartDate { get; set; } // TODO: to discuss
		public DateTime EndDate { get; set; } = new DateTime(9999, 12, 31); // TODO: to discuss
		public decimal TotalRate { get; set; }
		public string RegionCode { get; set; }
		public string OfficeCode { get; set; }
		public long PayeeBpNumber { get; set; } // TODO: to discuss
		public string PayeeStatusCode { get; set; } = "ACT";// TODO: to discuss
		//public string PensionNumber { get; set; }
		public int PensionType { get; set; } // TODO: to discuss
		public string RelationshipType { get; set; }
		//public int PayeeSequence { get; set; }
		public string OverrideReason { get; set; } // TODO: to discuss
		public DateTime PayeeStartDate { get; set; } // TODO: to discuss
		public DateTime PayeeEndDate { get; set; } // TODO: to discuss
		public decimal AssignedAmount { get; set; } // TODO: to discuss (duplicate field)
		public string BankCode { get; set; } // TODO: to discuss (duplicate field)
		public string BranchCode { get; set; } // TODO: to discuss (duplicate field)
		public string AccountNumber { get; set; } // TODO: to discuss
		public long LastEmployerBP { get; set; } // TODO: to discuss
		public DateTime DateOfBirth { get; set; } // TODO: to discuss (duplicate field)
		public DateTime DateOfEvent { get; set; }
		public int ContributionPeriod { get; set; } // TODO: to discuss
		public int Credits { get; set; }
		public string CalculationProcedure { get; set; } // TODO: to discuss
		public string DoubleOrphan { get; set; } // TODO: to discuss
		public string WithSP { get; set; } // TODO: to discuss
		public decimal AverageInsurableEarnings { get; set; } // TODO: to discuss
		public decimal LastSalary { get; set; } // TODO: to discuss
		public int Percentage { get; set; } // TODO: to discuss
		public string Formula { get; set; } // TODO: to discuss
		//public decimal InterestPeriod { get; set; }
		//public decimal InterestPercentage { get; set; }
		//public decimal InterestAmount { get; set; }
		public string RefundOption { get; set; } // TODO: to discuss
		//public decimal TotalContributed { get; set; }
		//public decimal PayableAmount { get; set; }
		public DateTime LastPaymentDate { get; set; } // TODO: to discuss
		public string Documents { get; set; }
		public string OtherDocument { get; set; }
		public int UserId { get; set; }
		public string Username { get; set; }

		/// <summary>
		/// An object that contains the Beneficiary's banking details data to the employee.
		/// </summary>
		public List<BeneficiaryBankDetailsRequestDto> BeneficiaryBankDetailsRequestDtos { get; set; }

		/// <summary>
		/// A list of the dependant's documents.
		/// </summary>
		public List<DependantDocumentDto> DependantDocumentDtos { get; set; }

        public BeneficiaryPersonDto PersonDto { get; set; }
        public List<BeneficiaryPersonDto> BeneficiaryPersonDtos { get; set; }

        public long CalculationReference { get; set; }
    }
}
