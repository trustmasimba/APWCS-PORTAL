using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Portal.Models;
using Portal.SelectLists.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AppClasses
{
    public class GetDescriptions
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDescriptions( 
            ApplicationSettings applicationSettings,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettings;
        }
        
        public string GetDescription(string option, string code)
        {
            string desc = string.Empty;
            LookUpListApi lookUp = new LookUpListApi(_httpContextAccessor, _applicationSettings);
            switch (option)
            {
                case "Nationality":
                    List<Nationality> list = lookUp.GetNationalitiesAsync().Result.ToList();
                    Nationality nationality = list.Where(p => p.NationalityCode == Convert.ToInt32(code)).First();
                    if (nationality != null)
                    {
                        desc = nationality.NationalityDescription;
                    }
                    break;
                case "Country":
                    List<Country> countrylist = lookUp.GetCountriesAsync().Result.ToList();
                    Country country = countrylist.Where(p => p.Code == code).First();
                    if (country != null)
                    {
                        desc = country.Description;
                    }
                    break;
                case "City":
                    List<City> citylist = lookUp.GetCitiesAsync().Result.ToList();
                    int b = Convert.ToInt32(code);
                    City city = citylist.Where(p => p.CityCode == b).FirstOrDefault();
                    if (city != null)
                    {
                        desc = city.CityName;
                    }
                    break;
                case "Citizenship":
                    List<Citizenship> citizenlist = lookUp.GetCitizenshipsAsync().Result.ToList();
                    Citizenship citizen = citizenlist.Where(p => p.CitizenshipCode == Convert.ToInt16(code)).FirstOrDefault();
                    if (citizen != null)
                    {
                        desc = citizen.CitizenshipDescription;
                    }
                    break;
                case "TypeOfPerson":
                    List<TypeOfPerson> personlist = lookUp.GetTypesOfPersonAsync().Result.ToList();
                    TypeOfPerson person = personlist.Where(p => p.PersonTypeCode == code).First();
                    if (person != null)
                    {
                        desc = person.PersonTypeDescription;
                    }
                    break;
                case "Sex":
                    List<Sex> genderlist = lookUp.GetGenderAsync().Result.ToList();
                    Sex gender = genderlist.Where(p => p.Code == code).First();
                    if (gender != null)
                    {
                        desc = gender.CodeDescription;
                    }
                    break;
                case "MaritalStatusCode":
                    List<MaritalStatus> maritalStatuslist = lookUp.GetMaritalStatusesAsync().Result.ToList();
                    MaritalStatus maritalStatus = maritalStatuslist.Where(p => p.Code == code).First();
                    if (maritalStatus != null)
                    {
                        desc = maritalStatus.CodeDescription;
                    }
                    break;
                case "Title":
                    List<Title> Titlelist = lookUp.GetTitlesAsync().Result.ToList();
                    Title title = Titlelist.Where(p => p.TitleCode.Trim() == code.Trim()).First();
                    if (title != null)
                    {
                        desc = title.TitleDescription;
                    }
                    break;
                default:
                    desc = "";
                    break;
            }
            return desc;
        }
    }
}
