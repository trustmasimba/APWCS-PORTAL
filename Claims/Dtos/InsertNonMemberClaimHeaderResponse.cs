using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Claims.Dtos
{
    public class InsertNonMemberClaimHeaderResponse
    {
		/// <summary>
		/// ClaimGUID
		/// </summary>
		public Guid? ClaimGUID { get; set; }
		/// <summary>
		/// CalculationReference
		/// </summary>

		public int CalculationReference { get; set; }
		/// <summary>
		/// PensionNumber
		/// </summary>

		public string PensionNumber { get; set; }
		/// <summary>
		/// PayeeSequence
		/// </summary>
		/// 

		public int PayeeSequence { get; set; }
		/// <summary>
		/// InterestPeriod
		/// </summary>
		/// 
		public decimal InterestPeriod { get; set; }

		/// <summary>
		/// InterestPercentage
		/// </summary>
		public decimal InterestPercentage { get; set; }
		/// <summary>
		/// InterestAmount
		/// </summary>
		public decimal InterestAmount { get; set; }
		/// <summary>
		/// TotalContributed
		/// </summary>
		public decimal TotalContributed { get; set; }

		/// <summary>
		/// PayableAmount
		/// </summary>
		public decimal PayableAmount { get; set; }

	}
}
