using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Models
{
    public class PeriodDeclarationResponseDto : StatusResponse
    {
       public ContributionsHeader contributionsHeader { get; set; }

    }
}
