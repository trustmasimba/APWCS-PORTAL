using Microsoft.EntityFrameworkCore;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Services.Find
{
    public class FindEmployeeListingService : IFindEmployeeListingService
    {
        private readonly AppDbContext _context;
        public FindEmployeeListingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FormerEmployeesDto> GetFormerEmployeesAsync(long employerBusinessPartnerNumber,string columnIndex, 
                                                     string sortDirection,  string searchValue)
        {
            try
            {
                List<FormerEmployee> formerEmployees = await _context.FormerEmployees.FromSqlRaw<FormerEmployee>(
                                                         "[P4Portal].[uspGetInActiveEmployees] @BPN = " + employerBusinessPartnerNumber + ",  " +
                                                         " @SortCol = '" + columnIndex + "', @SortDir = N'" + sortDirection +
                                                            "', @Search = N'" + searchValue + "'").ToListAsync();

                if (formerEmployees is not null && formerEmployees.Any())
                {
                    FormerEmployee formerEmployee = formerEmployees.FirstOrDefault();
                    return new()
                    {
                        FormerEmployees = formerEmployees,
                        Totalrows = formerEmployee.TotalCount,
                        Totalrowsafterfiltering = formerEmployees.Count
                    };
                }
                else
                {
                    return new()
                    {
                        FormerEmployees = formerEmployees,
                        Totalrows = 0,
                        Totalrowsafterfiltering = 0
                    };
                }

            }
            catch(Exception exception)
            {
                //Serilog.Log.Error($"Former Employee => {exception.Message}");
                return new()
                {
                    FormerEmployees = null,
                    Totalrows = 0,
                    Totalrowsafterfiltering = 0
                };
            }
        }

        public async Task<CurrentEmployeesDto> GetCurrentEmployeesAsync(long employerBusinessPartnerNumber, string columnIndex,
                                                     string sortDirection, string searchValue)
        {
            try
            {
                List<CurrentEmployee> currentEmployees = await _context.CurrentEmployees.FromSqlRaw<CurrentEmployee>(
                                                         "[P4Portal].[uspGetActiveEmployees] @BPN = " + employerBusinessPartnerNumber + ",  " + 
                                                         " @SortCol = '" + columnIndex + "', @SortDir = N'" + sortDirection + 
                                                         "', @Search = N'" + searchValue + "'").ToListAsync();

                if (currentEmployees is not null && currentEmployees.Any())
                {
                    CurrentEmployee currentEmployee = currentEmployees.FirstOrDefault();
                    return new()
                    {
                        CurrentEmployees = currentEmployees,
                        Totalrows = currentEmployee.TotalCount,
                        Totalrowsafterfiltering = currentEmployees.Count
                    };
                }
                else
                {
                    return new()
                    {
                        CurrentEmployees = currentEmployees,
                        Totalrows = 0,
                        Totalrowsafterfiltering = 0
                    };
                }
            }
            catch (Exception exception)
            {
                //Serilog.Log.Error($"Former Employee => {exception.Message}");
                return new()
                {
                    CurrentEmployees = null,
                    Totalrows = 0,
                    Totalrowsafterfiltering = 0
                };
            }
        }

    }
}
