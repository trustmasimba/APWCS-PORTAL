using System;
using System.Collections.Generic;
using Portal.Claims.Dtos;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Claims.Dtos
{
    public class SaveClaimRequestDto
    {
        public long UserId { get; set; }
        public int Credits { get; set; }
        public int ClaimSeq { get; set; }
        public string WithSp { get; set; }
        public int Percentage { get; set; }
        public string Formula { get; set; }
        public string Username { get; set; }
        public string BankCode { get; set; }
        public int PensionType { get; set; }
        public string Documents { get; set; }
        public string ClaimType { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRate { get; set; }
        public string BranchCode { get; set; }
        public string RegionCode { get; set; }
        public string SchemeType { get; set; }
        public string OfficeCode { get; set; }
        public decimal LastSalary { get; set; }
        public long PayeeBpNumber { get; set; }
        public DateTime StartDate { get; set; }
        public string RefundOption { get; set; }
        public int WciF14Reference { get; set; }
        public string DoubleOrphan { get; set; }
        public long LastEmployerBp { get; set; }
        public DateTime DateOfEvent { get; set; }
        public string OtherDocument { get; set; }
        public string AccountNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime EffectiveDate { get; set; }
        public long ClaimantBpNumber { get; set; }
        public DateTime PayeeEndDate { get; set; }
        public DateTime DateReceived { get; set; }
        public string OverrideReason { get; set; }
        public DateTime PayeeStartDate { get; set; }
        public decimal AssignedAmount { get; set; }
        public string PayeeStatusCode { get; set; }
        public int ContributionPeriod { get; set; }
        public string RelationshipType { get; set; }
        public DateTime LastPaymentDate { get; set; }
        public long ContributorBpNumber { get; set; }
        public string CalculationProcedure { get; set; }
        public decimal AverageInsurableEarnings { get; set; }

        public IEnumerable<DependantDocumentDto> DependantDocumentDtos { get; set; }

        public List<BeneficiaryBankDetailsRequestDto> SaveMemberBankDetailsRequestDtos { get; set; }
        public List<BeneficiaryBankDetailsRequestDto> SaveBeneficiaryBankDetailsRequestDto { get; set; }
                                                      
    }
}

// using System;
// using System.Collections.Generic;
// using Portal.Claims.Dtos;
// using Portal.Services.BankDetails.Dtos;
// using Portal.Services.Documents.Dtos;
//
// namespace Portal.Services.Claims.Dtos
// {
//     public class SaveClaimRequestDto
//     {
//         public long UserId { get; set; }
//         public int Credits { get; set; }
//         public int ClaimSeq { get; set; }
//         public string WithSp { get; set; }
//         public int Percentage { get; set; }
//         public string Formula { get; set; }
//         public string Username { get; set; }
//         public string BankCode { get; set; }
//         public int PensionType { get; set; }
//         public string Documents { get; set; }
//         public string ClaimType { get; set; }
//         public DateTime EndDate { get; set; }
//         public decimal TotalRate { get; set; }
//         public string BranchCode { get; set; }
//         public string RegionCode { get; set; }
//         public string SchemeType { get; set; }
//         public string OfficeCode { get; set; }
//         public decimal LastSalary { get; set; }
//         public long PayeeBpNumber { get; set; }
//         public DateTime StartDate { get; set; }
//         public string RefundOption { get; set; }
//         public int WciF14Reference { get; set; }
//         public string DoubleOrphan { get; set; }
//         public long LastEmployerBp { get; set; }
//         public DateTime DateOfEvent { get; set; }
//         public string OtherDocument { get; set; }
//         public string AccountNumber { get; set; }
//         public DateTime DateOfBirth { get; set; }
//         public DateTime EffectiveDate { get; set; }
//         public long ClaimantBpNumber { get; set; }
//         public DateTime PayeeEndDate { get; set; }
//         public DateTime DateReceived { get; set; }
//         public string OverrideReason { get; set; }
//         public DateTime PayeeStartDate { get; set; }
//         public decimal AssignedAmount { get; set; }
//         public string PayeeStatusCode { get; set; }
//         public int ContributionPeriod { get; set; }
//         public string RelationshipType { get; set; }
//         public DateTime LastPaymentDate { get; set; }
//         public long ContributorBpNumber { get; set; }
//         public string CalculationProcedure { get; set; }
//         public decimal AverageInsurableEarnings { get; set; }
//
//         public IEnumerable<DependantDocumentDto> DependantDocumentDtos { get; set; }
//
//         public List<BeneficiaryBankDetailsRequestDto> SaveMemberBankDetailsRequestDtos { get; set; }
//                                                       
//     }
// }
//
//
// // using System;
// // using System.Collections.Generic;
// // using Portal.Services.BankDetails.Dtos;
// // using Portal.Services.Documents.Dtos;
// //
// // namespace Portal.Services.Claims.Dtos
// // {
// //     public class SaveClaimRequestDto
// //     {
// //         public long UserId { get; set; }
// //         public int Credits { get; set; }
// //         public int ClaimSeq { get; set; }
// //         public string WithSp { get; set; }
// //         public int Percentage { get; set; }
// //         public string Formula { get; set; }
// //         public string UserName { get; set; }
// //         public string BankCode { get; set; }
// //         public int PensionType { get; set; }
// //         public string Documents { get; set; }
// //         public string ClaimType { get; set; }
// //         public DateTime EndDate { get; set; }
// //         public decimal TotalRate { get; set; }
// //         public string BranchCode { get; set; }
// //         public string RegionCode { get; set; }
// //         public string SchemeType { get; set; }
// //         public string OfficeCode { get; set; }
// //         public decimal LastSalary { get; set; }
// //         public long PayeeBpNumber { get; set; }
// //         public DateTime StartDate { get; set; }
// //         public string RefundOption { get; set; }
// //         public int WciF14Reference { get; set; }
// //         public string DoubleOrphan { get; set; }
// //         public long LastEmployerBp { get; set; }
// //         public DateTime DateOfEvent { get; set; }
// //         public string OtherDocument { get; set; }
// //         public string AccountNumber { get; set; }
// //         public DateTime DateOfBirth { get; set; }
// //         public DateTime EffectiveDate { get; set; }
// //         public int ClaimantBpNumber { get; set; }
// //         public DateTime PayeeEndDate { get; set; }
// //         public DateTime DateReceived { get; set; }
// //         public string OverrideReason { get; set; }
// //         public DateTime PayeeStartDate { get; set; }
// //         public decimal AssignedAmount { get; set; }
// //         public string PayeeStatusCode { get; set; }
// //         public int ContributionPeriod { get; set; }
// //         public string RelationShipType { get; set; }
// //         public DateTime LastPaymentDate { get; set; }
// //         public long ContributorBpNumber { get; set; }
// //         public string CalculationProcedure { get; set; }
// //         public decimal AverageInsurableEarnings { get; set; }
// //
// //         public IEnumerable<DependantDocumentDto> DependantDocumentDtos { get; set; }
// //
// //         public SaveBankDetailsRequestDto SaveBeneficiaryBankDetailsRequestDto { get; set; }
// //     }
// // }