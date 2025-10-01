using System.Collections.Generic;

namespace Portal.Services.Employments.Dtos
{
    public class EmploymentResponseDto
    {
        public string StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public List<EmploymentDto> Employments { get; set; }
    }
}