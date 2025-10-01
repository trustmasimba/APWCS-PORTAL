using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Portal.EmploymentsConfirmation.Models
{
    public class EmploymentsConfirmationViewModel
    {
        public string? SSRNumber { get; set; }
        public List<EmploymentsConfirmationDto>? EmploymentsConfirmationRecords { get; set; }
        public List<SelectListItem>? Currencies { get; set; }

        public EmploymentsConfirmationViewModel()
        {
            EmploymentsConfirmationRecords = new List<EmploymentsConfirmationDto>();
            Currencies = new List<SelectListItem>();
        }
    }
}