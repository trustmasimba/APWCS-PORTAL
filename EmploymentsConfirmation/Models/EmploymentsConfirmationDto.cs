using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portal.EmploymentsConfirmation.Models
{
    public class EmploymentsConfirmationDto
    {

        [Key]
        [Column(TypeName = "nvarchar(50)")] // Changed from int to string
        public string MemberIdNumber { get; set; } = string.Empty;

        //[Display(Name = "Reference Number")]
        [Column(TypeName = "bigint")]
        public long ReferenceNumber { get; set; }

        [Display(Name = "SSR Number")]
        [Column(TypeName = "nvarchar(10)")]
        public string? SSRNumber { get; set; }

        [Display(Name = "First Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string? FirstName { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? Surname { get; set; }

        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Employer Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string? NameOfEmployer { get; set; }

        [Display(Name = "Employment Start Date")]
        public DateTime? FromDate { get; set; }

        [Display(Name = "Employment End Date")]
        public DateTime? ToDate { get; set; }

        [Column(TypeName = "nvarchar(6)")]
        public string? Currency { get; set; }

        [Display(Name = "Last Salary")]
        [Column(TypeName = "money")]
        public decimal? LastSalary { get; set; }

        [Display(Name = "Cause of Claim")]
        [Column(TypeName = "nvarchar(50)")]
        public string? CauseOfClaim { get; set; }

        public DateTime? CreationDate { get; set; }

        [Column(TypeName = "nvarchar(150)")]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "nvarchar(4)")]
        public string? CreationSource { get; set; }

        [Column(TypeName = "nvarchar(1)")]
        public string? ConfirmationStatus { get; set; }

        public DateTime? ConfirmationDate { get; set; }

        [Column(TypeName = "nvarchar(150)")]
        public string? ConfirmationDoneBy { get; set; }

        [Column(TypeName = "nvarchar(1)")]
        public string? Declined { get; set; }

        [Column(TypeName = "nvarchar(150)")]
        public string? DeclinedBy { get; set; }

        public DateTime? DateDeclined { get; set; }

        // Additional field that might be missing
        [Column(TypeName = "nvarchar(10)")]
        public string? SSNNumber { get; set; }
    }
    }
