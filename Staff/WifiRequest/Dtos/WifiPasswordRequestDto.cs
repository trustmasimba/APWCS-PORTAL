using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.WifiRequest.Dtos
{
    public class WifiPasswordRequestDto
    {
        public int RequestID { get; set; }
        public Guid SerialNumber { get; set; }
        public string GuestName { get; set; }
        public string Companyname { get; set; }
        public string PersonVisited { get; set; }
        public string ReasonForAccess { get; set; }
        public string RequestedBy { get; set; }
        public string JobTitle { get; set; }
        public int NumberOfTickets { get; set; }
        public string? ApproverNotes { get; set; }
        public DateTime DateRequested { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? DateApproved { get; set; }
        public string? ApprovalStatus { get; set; }
    }
}
