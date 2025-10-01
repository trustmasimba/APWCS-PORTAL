using Portal.Contributions.Models;
using System.Collections.Generic;

namespace Portal.Contributions.Dtos
{
    public class ContributionPreviewResponseDto
    {
        public string SuccessStatus { get; set; }
        public string Message { get; set; }
        public int EmmpCount { get; set; }
        public int pobsEmp { get; set; }
        public int wcifEmp { get; set; }
        public decimal pobsAmount { get; set; }
        public decimal wcifAmount { get; set; }
        public decimal POBSTOT { get; set; }
        public decimal APWCTOT { get; set; }
        public decimal percSuccess { get; set; }
        public int upPOBSempCount { get; set; }
        public int upAPWCSempCount { get; set; }
        public decimal upPOBSempAmount { get; set; }
        public decimal upAPWCSempAmount { get; set; }
        public int TotalSuccess { get; set; }
        public int TotalErrors { get; set; }
        public int TotalRecords { get; set; }
        public string batchNo { get; set; }
        public List<P4> data { get; set; }
    }
}
