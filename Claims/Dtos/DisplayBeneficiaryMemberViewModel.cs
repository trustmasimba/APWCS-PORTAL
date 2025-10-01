using System.Collections.Generic;
using Portal.Services.Employments.Dtos;

namespace Portal.Claims.Dtos
{
    public class DisplayBeneficiaryMemberViewModel
    {
        public string DateOfEvent { get; set; }
        public List<EmploymentViewModel> EmploymentViewModels { get; set; }
    }
}