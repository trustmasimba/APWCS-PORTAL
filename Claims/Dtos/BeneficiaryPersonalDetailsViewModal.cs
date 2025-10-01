using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Claims.Dtos
{
    public class BeneficiaryPersonalDetailsViewModal
    {
        public List<SelectListItem> GenderElements { get; set; }
        public List<SelectListItem> TitlesElements { get; set; }
        public IEnumerable<SelectListItem> AllCities { get; set; }
        public IEnumerable<SelectListItem> AllRegions { get; set; }
        public IEnumerable<SelectListItem> AllCountries { get; set; }
        public List<SelectListItem> CitizenshipElements { get; set; }
        public List<SelectListItem> NationalitiesElements { get; set; }
        public List<SelectListItem> MaritalStatusesElements { get; set; }
        public List<SelectListItem> RelationshipTypesElements { get; set; }
        public List<SelectListItem> CurrenciesDropDownElements { get; set; }
        public IEnumerable<SelectListItem> BanksDropDownElements { get; set; }
    }
}