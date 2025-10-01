using Portal.CustomValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.WifiRequest.Dtos
{
    public class GetWifiPasswordRequestsDto
    {
        [Required(ErrorMessage = "Start Date is required")]
        [IsNotGreaterThanNow]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [Required(ErrorMessage = "End Date is required")]
        [IsNotGreaterThanNow]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }
        public string RequestedByEmail { get; set; }
    }
}
