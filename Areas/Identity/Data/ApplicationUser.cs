using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Portal.Areas.Identity.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        // Existing OTP properties
        public DateTime? LastOtpVerification { get; set; }
        public string? CurrentOtp { get; set; }
        public DateTime? OtpExpiry { get; set; }
        public bool RequiresOtpVerification { get; set; }
        public bool RequiresPasswordChange { get; set; }

        // NEW OTP-related properties (add these)
        public int OtpResendAttemptCount { get; set; }
        public DateTime? LastOtpResendAttempt { get; set; }
        public DateTime? OtpLockoutEnd { get; set; }
        public int FailedOtpAttempts { get; set; }

        // Existing personal data properties
        [PersonalData]
        [Column(TypeName = "nvarchar(100)")]
        public string FirstName { get; set; }

        [PersonalData]
        [Column(TypeName = "nvarchar(100)")]
        public string LastName { get; set; }

        [PersonalData]
        [Column(TypeName = "nvarchar(14)")]
        public string IDNumber { get; set; }

        [PersonalData]
        [Column(TypeName = "nvarchar(200)")]
        public string Organisation { get; set; }

        [PersonalData]
        [Column(TypeName = "nvarchar(9)")]
        public string SSRNumber { get; set; }

        [PersonalData]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LastPayment { get; set; }

        [PersonalData]
        public DateTime DateEntered { get; set; } = DateTime.Now;

        [PersonalData]
        [Column(TypeName = "nvarchar(200)")]
        public string EnteredBy { get; set; }

        [PersonalData]
        public DateTime DateLastUpdated { get; set; } = DateTime.Now;

        [PersonalData]
        [Column(TypeName = "nvarchar(200)")]
        public string LastUpdatedBy { get; set; }

        [PersonalData]
        [Column(TypeName = "bit")]
        public bool Active { get; set; }

        // NEW: Additional tracking properties (optional)
        public string? LastOtpIpAddress { get; set; }
        public DateTime? LastOtpRequestTime { get; set; }
    }
}