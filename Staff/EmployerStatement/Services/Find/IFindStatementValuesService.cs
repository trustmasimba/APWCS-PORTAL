using Portal.Staff.EmployerStatement.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerStatement.Services.Find
{
    public interface IFindStatementValuesService
    {
        Task<List<StatementDto>> GetStatementAsync(GetEmployerStatementRequestDto req);
    }
}
