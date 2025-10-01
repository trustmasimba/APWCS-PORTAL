using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portal.Models;
using Portal.SelectLists.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AppClasses
{
    public class LookUpLists
    {
        private readonly AppDbContext _context;
        private IHttpContextAccessor _accessor;
        public LookUpLists(AppDbContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
        }
        public List<Nationality> GetNationalities()
        { 
            return _context.Nationalities
                .FromSqlRaw<Nationality>("Select * from [REG].[tblNationality]")
                .OrderByDescending(b => b.NationalityDescription)
                .ToList();
        }

        public List<TypeOfPerson> GetTypesOfPerson()
        {
            return _context.TypesOfPerson.
                FromSqlRaw<TypeOfPerson>("Select * from [REG].[tblTypeOfPerson] where PersonTypeCode = 0")
                .OrderBy(b => b.PersonTypeCode)
                .ToList();
        }


        public List<Title> GetTitles()
        {
            return _context.Titles
                .FromSqlRaw<Title>("Select * from [REG].[tblTitle]")
                .OrderBy(b => b.TitleCode)
                .ToList();
        }

        public List<Sex> GetGender()
        {
            return _context.Gender
                .FromSqlRaw<Sex>("Select * from [REG].[tblGender]")
                .OrderBy(b => b.Code)
                .ToList();
        }

        public List<MaritalStatus> GetMaritalStatuses()
        {
            return _context.MaritalStatuses
                .FromSqlRaw<MaritalStatus>("Select * from [REG].[tblMaritalStatus]")
                .OrderBy(b => b.Code)
                .ToList();
        }

        public List<Citizenship> GetCitizenships()
        {
            return _context.Citizenships
                .FromSqlRaw<Citizenship>("Select * from [REG].[tblCitizenship]")
                .OrderByDescending(b => b.CitizenshipDescription)
                .ToList();
        }
        public List<Country> GetCountries()
        {
            return _context.Countries
                .FromSqlRaw<Country>("Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from [REG].[tblCountry] Order by COUNTRY_NAME DESC")
                .ToList();
        }

        public List<City> GetCities()
        {
            return _context.Cities.FromSqlRaw<City>("Select * from [REG].[tblCity]").ToList();
        }


        public List<Regions> GetRegions()
        {
            return _context.Region
                .FromSqlRaw<Regions>("Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                .ToList();
        }

        public List<EmploymentStatus> GetEmploymentStatuses()
        {
            return _context.EmploymentStatuses
                .FromSqlRaw<EmploymentStatus>("Select * from [REG].[tblStatusOfEmployment] where StatusOfEmploymentCode not in(4)")
                .ToList();
        }

        public List<EmploymentNature> GetEmploymentNatures()
        {
            return _context.EmploymentNatures
                .FromSqlRaw<EmploymentNature>("Select * from [REG].[tblNatureOfEmployment]")
                .ToList();
        }

        public List<Ministry> GetMinistries()
        {
            return _context.Ministries.FromSqlRaw<Ministry>("Select * from [REG].[tblGovernmentMinistry]").ToList();
        }

       
    }



}
