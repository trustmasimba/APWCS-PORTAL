using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmployerInspection.Dtos
{
    public class InspectionSheetRequestDto
    {
        [Required(ErrorMessage = "Starting period is required")]
        public string SelectionRangeStart { get; set; }

        [Required(ErrorMessage = "Ending period is required")]
        public string SelectionRangeEnd { get; set; }
    }
}
