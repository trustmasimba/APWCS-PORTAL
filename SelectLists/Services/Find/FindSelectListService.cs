using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portal.Models;
using Portal.SelectLists.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.SelectLists.Services.Find
{
    public class FindSelectListService : IFindSelectListService
	{
        private readonly AppDbContext _context;

        public FindSelectListService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<City>> GetCities()
        {
            List<City> cities = await _context.Cities
                .FromSqlRaw<City>("Select * from REG.tblCity")
                .OrderBy(city => city.CityName)
                .ToListAsync();

            return cities.Select(city => new City
            {
                CityCode = city.CityCode,
                CityName = city.CityName.Trim()
            }).ToList();

        }

		public async Task<List<Sex>> GetGender()
		{
			return await _context.Gender
				.FromSqlRaw<Sex>("Select * from [REG].[tblGender]")
				.OrderBy(sex => sex.Code)
				.ToListAsync();
		}

		public async Task<List<Title>> GetTitles()
		{
			List<Title> titles = await _context.Titles
				.FromSqlRaw<Title>("Select * from [REG].[tblTitle]")
				.OrderBy(title => title.TitleCode)
				.ToListAsync();

			return titles.Select(title => new Title
			{
				TitleCode = title.TitleCode.Trim(),
				TitleDescription = title.TitleDescription.Trim()
			}).ToList();
		}

		public async Task<List<Regions>> GetRegions()
		{
			return await _context.Region
				.FromSqlRaw<Regions>("Select * from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
				.ToListAsync();
		}

		public async Task<List<Country>> GetCountries()
		{
			return await _context.Countries
				.FromSqlRaw<Country>("Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description " +
									 "from [REG].[tblCountry] Order by COUNTRY_NAME DESC")
				.ToListAsync();
		}

		public async Task<List<Ministry>> GetMinistries()
		{
			return await _context.Ministries.FromSqlRaw<Ministry>("Select * from [REG].[tblGovernmentMinistry]")
				.ToListAsync();
		}

		public async Task<List<TypeOfPerson>> GetPersonTypes()
		{
			return await _context.TypesOfPerson
				.FromSqlRaw<TypeOfPerson>("Select * from [REG].[tblTypeOfPerson]")
				.OrderBy(personType => personType.PersonTypeCode)
				.ToListAsync();
		}

		public async Task<List<Citizenship>> GetCitizenship()
		{
			return await _context.Citizenships
				.FromSqlRaw<Citizenship>("Select * from [REG].[tblCitizenship]")
				.OrderByDescending(b => b.CitizenshipDescription)
				.ToListAsync();
		}

		public async Task<List<Nationality>> GetNationalities()
		{
			return await _context.Nationalities
				.FromSqlRaw<Nationality>("Select * from [REG].[tblNationality]")
				.OrderByDescending(nationality => nationality.NationalityDescription)
				.ToListAsync();
		}

		public async Task<List<MaritalStatus>> GetMaritalStatuses()
		{
			return await _context.MaritalStatuses
				.FromSqlRaw<MaritalStatus>("Select * from [REG].[tblMaritalStatus]")
				.OrderBy(b => b.Code)
				.ToListAsync();
		}

		public async Task<List<RelationshipType>> GetRelationshipTypes()
		{
			return await _context.RelationshipTypes
				.FromSqlRaw<RelationshipType>("Select * from [REG].[vwRelationshipType]")
				.OrderBy(b => b.Code)
				.ToListAsync();
		}

		public async Task<List<EmploymentNature>> GetEmploymentNatures()
		{
			return await _context.EmploymentNatures
				.FromSqlRaw<EmploymentNature>("Select * from [REG].[tblNatureOfEmployment]")
				.ToListAsync();
		}

		public async Task<List<EmploymentStatus>> GetEmploymentStatuses()
		{
			return await _context.EmploymentStatuses
				.FromSqlRaw<EmploymentStatus>("Select * from [REG].[tblStatusOfEmployment]"
											  + " where StatusOfEmploymentCode not in(4)")
				.ToListAsync();
		}

		public async Task<List<Banks>> GetBanks()
		{
			return await _context.Bank
				.FromSqlRaw<Banks>("EXEC SelfServicePortal.uspGetBanks")
				.ToListAsync();
		}

		public async Task<List<Branches>> GetBankBranches(string bankCode)
		{
			List<Branches> branches = await _context.Branch
				.FromSqlRaw<Branches>("EXEC SelfServicePortal.uspGetBranches @BankCode = {0}", bankCode)
				.ToListAsync();

			return branches.Select(branch => new Branches
			{
				Code = branch.Code.Trim(),
				CodeDescription = branch.CodeDescription.Trim()
			}).ToList();
		}

		public List<SelectListItem> GetYesOrNoOption()
        {
			List<SelectListItem> options = new List<SelectListItem>();
			options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
			options.Add(new SelectListItem { Value = "N", Text = "No" });
            return options;
		}

		public async Task<List<EmployerType>> GetEmployerType()
		{
			return await _context.EmployerTypes
				.FromSqlRaw<EmployerType>("SELECT EmployerTypeCode ,EmployerTypeDescription FROM REG.tblEmployerType")
				.ToListAsync();
		}

		public async Task<List<CompanyType>> GetCompanyType()
		{
			return await _context.CompanyTypes
				.FromSqlRaw<CompanyType>("SELECT CompanyTypeCode,CompanyTypeDescription FROM REG.tblCompanyType")
				.ToListAsync();
		}

		public async Task<List<Industry>> GetIndustry()
		{
			return await _context.Industries
				.FromSqlRaw<Industry>("SELECT LTRIM(RTRIM(IndustryCode)) As IndustryCode ,IndustryName FROM REG.tblIndustryCodes order by IndustryCode ASC")
				.ToListAsync();
		}

		public async Task<List<Scheme>> GetSchemeType()
		{
			List<Scheme> schemes = await _context.Schemes
				.FromSqlRaw<Scheme>("SELECT * FROM REG.tblSchemeType where SchemeTypeCode <> 'INFR'")
				.OrderBy(scheme => scheme.SchemeTypeCode)
                .ToListAsync();

            return schemes.Select(scheme => new Scheme
			{
				SchemeTypeCode = scheme.SchemeTypeCode.Trim(),
				SchemeTypeDescription = scheme.SchemeTypeDescription.Trim()
            }).ToList();
        }

		public async Task<List<DirectorType>> GetDirectorType()
		{
			return await _context.DirectorTypes.FromSqlRaw<DirectorType>("Select Code, CodeDescription from Reg.vwDirectorTypes")
				.ToListAsync();
		}

		public async Task<List<Currency>> GetActiveCurrencies()
		{
			return await _context.Currencies.FromSqlRaw<Currency>("COL.SelectActiveCurrency")
				.ToListAsync();
		}

		public async Task<List<Currency>> GetActiveAndInactiveCurrencies()
		{
			return await _context.Currencies.FromSqlRaw<Currency>("COL.SelectActiveAndInactiveCurrency")
				.ToListAsync();
		}
		
		public async Task<List<EmployerNameAndSSR>> GetEmployersLinkedToUser(string emailAddress)
		{
			List<EmployerNameAndSSR> employerNameAndSsrs = await _context.EmployersNameAndSSR
				.FromSqlRaw<EmployerNameAndSSR>("EXEC REG.uspGetEmployersLinkedToEmployerRep @EmailAddress = {0}", emailAddress)
				.ToListAsync();

			return employerNameAndSsrs;
		}

	}
}
