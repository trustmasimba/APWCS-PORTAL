using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class Contribution
    { 

		public string SSRNumber { get; set; }
		public string SSNNumber { get; set; }
	    public string NationalID { get; set; }
	    public string Surname { get; set; }
	    public string Firstname { get; set; }
	    public string Period { get; set; }
		public DateTime StartDate { get; set; }
	    public DateTime EndDate { get; set; }
		public  decimal NPSInsEarning { get; set; }
		public string Currency { get; set; }
		public decimal NPSContrib { get; set; }
			//--,[BasicWCIF]
		public decimal ActualInsEarning { get; set; }
		public decimal InsEarningVariance { get; set; }
		public  decimal ActualContri { get; set; }
	    public decimal NPSContribVariance { get; set;  }
		public long BPNumber { get; set; }
		public  DateTime BirthDate { get; set; }
		public string CapturedBy { get; set; }
		public  DateTime DateCaptured { get; set; }

	}
}
