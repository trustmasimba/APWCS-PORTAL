using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Models
{
    public class SchemesRatesResponseDto : StatusResponse
    {
        public SchemesRates schemesRates { get; set; }
    }
}
