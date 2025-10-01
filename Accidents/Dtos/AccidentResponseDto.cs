using System.Collections.Generic;

namespace Portal.Accidents.Dtos
{
    public class AccidentResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public List<AccidentDto> AccidentsDetails { get; set; }
    }
}