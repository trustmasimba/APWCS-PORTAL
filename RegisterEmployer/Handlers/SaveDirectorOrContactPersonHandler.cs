using Portal.EventLog.Services;
using Portal.Models;
using Portal.RegisterEmployer.Models;
using Portal.RegisterEmployer.Services.Save;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Handlers
{
    public class SaveDirectorOrContactPersonHandler : ISaveDirectorOrContactPersonHandler
    {
        private readonly ISaveDirectorService _saveDirectorService;
        private readonly ISaveContactPersonService _saveContactPersonService;
        private readonly ILogService _logService;

        public SaveDirectorOrContactPersonHandler(ISaveDirectorService saveDirectorService,
                                                  ISaveContactPersonService saveContactPersonService,
                                   ILogService logService)
        {
            _saveDirectorService = saveDirectorService;
            _saveContactPersonService = saveContactPersonService;
            _logService = logService;

        }

        public async Task<bool> InvokeSaveDirectorService(List<ContactPersonOrDirector> contactPersonsOrDirectors,
                                                          long employerBusinessPartnerNumber,
                                                          string UserName)
        {
            if (contactPersonsOrDirectors.Any())
            {
                foreach (ContactPersonOrDirector contactPersonOrDirector in contactPersonsOrDirectors)
                {
                    if(contactPersonOrDirector.IsDirector.Equals("Y") == true)
                    await _saveDirectorService.InsertDirector(contactPersonOrDirector, employerBusinessPartnerNumber, UserName);
                    if (contactPersonOrDirector.IsContactPerson.Equals("Y") == true)
                        await _saveContactPersonService.InsertContactPerson(contactPersonOrDirector, employerBusinessPartnerNumber, UserName); ;
                }

                return true;
            }
            return false;
        }
    }
}
