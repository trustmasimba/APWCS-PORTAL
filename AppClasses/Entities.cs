using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AppClasses
{
    public class Entities
    {
        private readonly AppDbContext _context;
        private IHttpContextAccessor _accessor;
        public Entities(AppDbContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
        }

        public long EmployerBPNumber(string SSRNumber)
        {
            Employer employer = new Employer();
            employer = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SSRNumber)
                  .ToList().FirstOrDefault();
            if (employer == null)
            {
                return 0;
            }
            else
            {
                return employer.BusinessPartnerNumber;
            }
        }
        public Employer EmployerDetails(string SSRNumber)
        {
            Employer employer = new Employer();
            employer = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SSRNumber)
                  .ToList().FirstOrDefault();
            if (employer == null)
            {
                return null;
            }
            else
            {
                return employer;
            }
        }




    }
}
