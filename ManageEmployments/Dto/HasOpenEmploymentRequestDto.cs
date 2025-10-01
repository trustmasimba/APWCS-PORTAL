using System;

namespace Portal.ManageEmployments.Dto
{
    public class HasOpenEmploymentRequestDto
    {
        /*
         * PersonBP,
                    BPN.ToString(), Convert.ToInt32(EmploymentSq), Convert.ToDateTime(StartDate), endDates
         */
        public DateTime? EndDate { get; set; }
        public DateTime StartDate { get; set; }
        public int EmploymentSequence { get; set; }
        public long EmployeeBusinessPartnerNumber { get; set; }
        public long EmployerBusinessPartnerNumber { get; set; }
    }
}