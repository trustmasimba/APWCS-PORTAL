using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Models;
using Portal.SelectLists.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.SelectLists.Services.Find
{
    public interface IFindSelectListService
    {
		Task<List<City>> GetCities();

		Task<List<Sex>> GetGender();

		Task<List<Title>> GetTitles();
		
		Task<List<Regions>> GetRegions();

		Task<List<Country>> GetCountries();
		Task<List<Ministry>> GetMinistries();

		Task<List<TypeOfPerson>> GetPersonTypes();

		Task<List<Citizenship>> GetCitizenship();

		Task<List<Nationality>> GetNationalities();
		
		Task<List<MaritalStatus>> GetMaritalStatuses();

		Task<List<RelationshipType>> GetRelationshipTypes();

		Task<List<EmploymentNature>> GetEmploymentNatures();

		Task<List<EmploymentStatus>> GetEmploymentStatuses();
		
		Task<List<Banks>> GetBanks();

		Task<List<Branches>> GetBankBranches(string bankCode);

		List<SelectListItem> GetYesOrNoOption();

		Task<List<EmployerType>> GetEmployerType();

		Task<List<CompanyType>> GetCompanyType();

		Task<List<Industry>> GetIndustry();

		Task<List<Scheme>> GetSchemeType();

		Task<List<DirectorType>> GetDirectorType();

		Task<List<Currency>> GetActiveCurrencies();
		Task<List<Currency>> GetActiveAndInactiveCurrencies();
		Task<List<EmployerNameAndSSR>> GetEmployersLinkedToUser(string emailAddress);
	}
}
