using Portal.Accidents.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.PreparedClaim.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Portal.Accidents.Services.Mapping
{
    public class APWCSAccidentMappingService : IAPWCSAccidentMappingService
    {
        public AccidentRequestDto MapToAccidentRequestDto(PreparedAPWCSClaimDto preparedClaim, List<DependantDocumentDto> documents)
        {
            if (preparedClaim?.FindPrincipalMemberResponseDto?.PrincipalMemberDetails == null)
                throw new ArgumentException("Prepared claim or principal member details are null");

            var principalMember = preparedClaim.FindPrincipalMemberResponseDto.PrincipalMemberDetails;
            var employmentDetails = preparedClaim.EmploymentDetails?.FirstOrDefault();
            var accidentDetails = preparedClaim.AccidentDetails;
            var accidentDescription = preparedClaim.AccidentDescription;

            var accidentRequest = new AccidentRequestDto
            {
                // Principal Member Information
                ContributorBPNumber = principalMember.BpNumber,
                EmployerBPNumber = principalMember.BpNumber,

                // Accident Status and Type
                AccidentStatusCodes = "NEW",
                SchemeType = "APWCS",
                AccidentType = accidentDetails?.CauseOfClaim ?? "Accident",
                AccidentSeq = 0,

                // Dates and Times
                ReportingDateOfAccident = DateTime.Now,
                DateOfAccident = accidentDetails?.DateOfAccident ?? DateTime.Now,
                TimeOfAccident = accidentDetails?.TimeOfAccident ?? DateTime.Now.ToString("HH:mm"),

                // Location and Description
                PlaceOfOccurance = accidentDescription?.PlaceOfOccurrence ?? accidentDetails?.Region,
                DetailsOfInjuries = accidentDescription?.AccidentDetails ?? string.Empty,
                BodyPartInjured = accidentDescription?.BodyPartInjured,

                // Employment Information
                Occupation = employmentDetails?.Occupation ?? accidentDetails?.Occupation,
                BaseSalary = employmentDetails?.BasicMonthlyEarnings ?? accidentDetails?.BasicMonthlyEarnings ?? 0,
                Currency = employmentDetails?.Currency ?? accidentDetails?.SalaryCurrency ?? "USD",

                // Accident Details
                TypeOfAccident = accidentDescription?.TypeOfAccident,
                NatureOfInjury = accidentDescription?.NatureOfInjury,
                GradualOnset = "N",
                ActingInLineOfDuty = accidentDescription?.WasActionInlineWithOrders == true ? "Y" : "N",

                // Financial Information
                SalaryAtAccidentDate = employmentDetails?.BasicMonthlyEarnings ?? accidentDetails?.BasicMonthlyEarnings ?? 0,
                PercentageDisability = decimal.Zero,
                PDEffectiveDate = DateTime.Parse("31 December, 9999"),

                // Personal Information
                MaritalStatus = principalMember.MaritalStatusCode ?? "Unknown",
                Region = accidentDetails?.Region ?? employmentDetails?.Region,

                // Accident Classification
                Fatal = "N",
                Rate = decimal.One,
                ThirdPartStatus = "N",
                InsuranceStatus = "Active",
                Category = accidentDetails?.CauseOfClaim ?? "Accident",
                ClassOfCase = "Standard",

                // Work Details
                ActivityOfWorkman = accidentDescription?.AccidentDetails,
                AgencyOfAccident = accidentDescription?.AgencyOfAccident,
                UnsafeFactor = accidentDescription?.UnsafeFactor,

                // Dates and Reviews
                DateOfReview = DateTime.Parse("31 December, 9999"),
                HowAccidentOccured = accidentDescription?.AccidentDetails,

                // Submission Details
                LateSubmissionAmount = decimal.Zero,
                NumberOfDaysOfLateSubmission = 0,

                // Employer Declaration
                EmployerDeclaration = "Y",
                DeclarationDate = DateTime.Now,

                // Duty Information
                OffDutyFrom = DateTime.Parse("31 December, 9999"),
                OffDutyTo = DateTime.Parse("31 December, 9999"),
                NumberOfOffDutyDays = 0,

                // Working Hours
                NormalWorkingHoursFrom = accidentDescription?.NormalWorkingHoursFrom,
                NormalWorkingHoursTo = accidentDescription?.NormalWorkingHoursTo,
                OvertimeHoursFrom = accidentDescription?.OvertimeHoursFrom,
                OvertimeHoursTo = accidentDescription?.OvertimeHoursTo,

                // User Information
                UserName = "PublicUser",
                UserId = 0,

                // Documents - Use the passed documents parameter
                DependantDocumentDtos = documents ?? new List<DependantDocumentDto>()
            };

            return accidentRequest;
        }
    }
}