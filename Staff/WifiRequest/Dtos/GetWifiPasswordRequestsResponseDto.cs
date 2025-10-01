using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.WifiRequest.Dtos
{
    public class GetWifiPasswordRequestsResponseDto : ResponseDto
    {
        public List<WifiPasswordRequestDto> WifiPasswordRequestDtos { get; set; }
    }
}
