using Portal.ManageEmployments.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.ManageEmployments.Dto
{
    public class FindPersonBasicDetailsResponseDto : StatusResponse
    {
        public PersonBasicDetails personBasicDetails { get; set; }
    }
}
