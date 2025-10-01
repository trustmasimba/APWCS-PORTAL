using System;

namespace Portal.Accidents.Dtos
{
    public class APWCSSubmissionResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string PrincipalMemberId { get; set; }
        public string ReasonForClaim { get; set; }
    }
}
