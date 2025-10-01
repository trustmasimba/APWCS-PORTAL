using System.Collections.Generic;
using Portal.Services.Employments.Dtos;

namespace Portal.Claims.Dtos
{
    public class DisplayPrincipalMemberViewModel
    {
        public string DateOfEvent { get; set; }
        public List<EmploymentDto> EmploymentDtos { get; set; }
    }
}