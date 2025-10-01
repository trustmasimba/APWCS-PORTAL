using Microsoft.EntityFrameworkCore;
using Portal.RegisterEmployer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Services.Find
{
    public class FindEmployerRegistrationDocumentsService : IFindEmployerRegistrationDocumentsService
    {
        private readonly AppDbContext _context;

        public FindEmployerRegistrationDocumentsService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<EmployerDocument>> GetEmployerDocumentNamesAsync()
        {
            return await _context.EmployerDocuments.FromSqlRaw<EmployerDocument>("EXEC DocumentManagement.uspGetEmployerDocumentTypesLinked ").ToListAsync();

        }

    }
}
