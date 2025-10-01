using System;
using System.Collections.Generic;
using Portal.Accidents.Dtos;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PreparedClaim.Dtos
{
    public class PreparedAPWCSClaimDto
    {
        public string CauseOfClaim { get; set; }
        public DateTime DateOfEvent { get; set; }
        public BankDetailDto BankDetails { get; set; }
        public List<BenefitDto> BenefitDtos { get; set; }
        public BeneficiaryDto BeneficiaryDto { get; set; }
        public string CauseOfClaimDescription { get; set; }
        public SaveBankDetailsRequestDto SaveBankDetailsRequestDto { get; set; }
        public FindPrincipalMemberResponseDto FindPrincipalMemberResponseDto { get; set; }

        // Add accident details as a property
        public APWCSAccidentDetailsDto AccidentDetails { get; set; }

        // You might also want to add employment details if needed
        public List<APWCSEmploymentDetailsDto> EmploymentDetails { get; set; }

        // Add accident description property
        public APWCSAccidentDescriptionDto AccidentDescription { get; set; }

        public List<DependantDocumentDto> UploadedDocuments { get; set; }


        public APWCSContactDetailsDto ContactDetails { get; set; }

    }
}