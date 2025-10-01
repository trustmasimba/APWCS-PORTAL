using Portal.ManageEmployments.Models;
using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.PersonRegistration.Dtos
{
    public class PersonDetailsEmploymentAndDependantsDto : PersonDto
    {
        public IEnumerable<Dependant> Dependants { get; set; }
        public IEnumerable<Employmnt> Employments { get; set; }
    }
}
