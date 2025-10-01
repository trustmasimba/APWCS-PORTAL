using System.Collections.Generic;

namespace Portal.Services.Benefits.Dtos
{
    public class BenefitTypeResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public List<BenefitDto> BenefitTypes { get; set; }
    }
}