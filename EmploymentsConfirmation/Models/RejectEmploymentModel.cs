using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.EmploymentsConfirmation.Models
{
    public class RejectEmploymentModel
    {
        [Required]
        public string MemberIdNumber { get; set; }

        [Required]
        public string NameOfEmployer { get; set; }

        [Required]
        public DateTime? FromDate { get; set; }

        public string SSRNumber { get; set; }

        public string UserName { get; set; }

        public long? ReferenceNumber { get; set; }
    }
}
