using Portal.RegisterEmployer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Handlers
{
    public interface ISaveDirectorOrContactPersonHandler
    {
        Task<bool> InvokeSaveDirectorService(List<ContactPersonOrDirector> contactPersonsOrDirectors,
                                                          long employerBusinessPartnerNumber,
                                                          string UserName);
    }
}
