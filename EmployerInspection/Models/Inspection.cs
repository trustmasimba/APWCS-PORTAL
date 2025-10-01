using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmployerInspection.Models
{
    public class Inspection
    {
        public string SSRNumber { get; set; }
        public string Period { get; set; }
        public string Year { get; set; }
        public string Month { get; set; }
        public Int32? POBSNumofworkers { get; set; }
        public Int32? APWCSNumofworkers { get; set; }
        public decimal? InsurableEarningPOBS { get; set; }
        public decimal? POBSContribution { get; set; }
        public decimal? POBSSurcharge { get; set; }
        public decimal? P4sLatePenalty { get; set; }
        public decimal? InsurableEarningAPWCS { get; set; }
        public decimal? APWCSPremiums { get; set; }
        public decimal? APWCSPenalty { get; set; }
        public decimal? TotalForMonth { get; set; }
        public decimal? POBSAmtPaid { get; set; }
        public decimal? APWCSAmtPaid { get; set; }
        public decimal? TotalPaid { get; set; }
        public decimal? POBSVariance { get; set; }
        public decimal? APWCSVariance { get; set; }

        public string DateLastPaidPOBS { get; set;}

        public string DateLastPaidAPWCS { get; set; }

        public string APWCSReceiptNumber { get; set; }

        public decimal? POBSBillAdjustment { get; set; }

        public decimal? APWCSBillAdjustment { get; set; }

        public DateTime? DateCaptured { get; set; }

        public string CapturedBy { get; set; }

        public string LastEditedBy { get; set; }

        public DateTime? DateLastEdited { get; set; }
    }
}
