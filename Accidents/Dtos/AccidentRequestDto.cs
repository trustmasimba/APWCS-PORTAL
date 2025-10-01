using System;
using System.Collections.Generic;
using Portal.Services.Documents.Dtos;

namespace Portal.Accidents.Dtos
{
    public class AccidentRequestDto
    {
        public long ContributorBPNumber { get; set; }
        public long EmployerBPNumber { get; set; }
        public string AccidentStatusCodes { get; set; }
        public string SchemeType { get; set; } = "APWCS";
        public string AccidentType { get; set; } = string.Empty;
        public int AccidentSeq { get; set; } = 0;
        public DateTime ReportingDateOfAccident { get; set; }

        public string PlaceOfOccurance { get; set; }

        public string DetailsOfInjuries { get; set; } = string.Empty;

        public string BodyPartInjured { get; set; }
        //=======
        public string Occupation { get; set; }
        public decimal BaseSalary { get; set; }
        public string Currency { get; set; }
        public DateTime DateOfAccident { get; set; }
        public string TimeOfAccident { get; set; }
        //=======
        public string TypeOfAccident { get; set; }

        public string NatureOfInjury { get; set; }

        public string GradualOnset { get; set; } = "N";

        public string ActingInLineOfDuty { get; set; }

        public decimal SalaryAtAccidentDate { get; set; }

        public decimal PercentageDisability { get; set; } = decimal.Zero;

        public DateTime PDEffectiveDate { get; set; } = DateTime.Parse("31 December, 9999");

        public string MaritalStatus { get; set; }

        public string Region { get; set; }

        public string Fatal { get; set; } = "N";

        public decimal Rate { get; set; } = decimal.One;

        public string ThirdPartStatus { get; set; }

        public string InsuranceStatus { get; set; }

        public string Category { get; set; } = string.Empty;

        public string ClassOfCase { get; set; }

        public string ActivityOfWorkman { get; set; }

        public string AgencyOfAccident { get; set; }

        public string UnsafeFactor { get; set; }

        public DateTime DateOfReview { get; set; } = DateTime.Parse("31 December, 9999");

        public string HowAccidentOccured { get; set; }
        public decimal LateSubmissionAmount { get; set; }

        public int NumberOfDaysOfLateSubmission { get; set; }

        public string EmployerDeclaration { get; set; } = "N";

        public DateTime DeclarationDate { get; set; } = DateTime.Now;

        public DateTime OffDutyFrom { get; set; } = DateTime.Parse("31 December, 9999");

        public DateTime OffDutyTo { get; set; } = DateTime.Parse("31 December, 9999");

        public int NumberOfOffDutyDays { get; set; } = 0;

        public string NormalWorkingHoursFrom { get; set; }

        public string NormalWorkingHoursTo { get; set; }

        public string OvertimeHoursFrom { get; set; }

        public string OvertimeHoursTo { get; set; }

        public string UserName { get; set; }

        public long UserId { get; set; }

        public List<DependantDocumentDto> DependantDocumentDtos { get; set; }
    }
}