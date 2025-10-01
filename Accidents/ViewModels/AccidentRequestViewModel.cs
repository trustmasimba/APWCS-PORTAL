using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Accidents.Dtos;

namespace Portal.Accidents.ViewModels
{
    public class AccidentRequestViewModel
    {
        public AccidentRequestDto AccidentRequestDto { get; set; }
        public IEnumerable<SelectListItem> ClaimTypes { get; set; }
        public IEnumerable<SelectListItem> RegionCodes { get; set; }
        public IEnumerable<SelectListItem> CurrencyCodes { get; set; }
        public IEnumerable<SelectListItem> OccupationCodes { get; set; }
        public IEnumerable<SelectListItem> ClassOfCaseCodes { get; set; }
        
        public IEnumerable<SelectListItem> UnsafeFactorCodes { get; set; }
        public IEnumerable<SelectListItem> TypeOfAccidentCodes { get; set; }
        public IEnumerable<SelectListItem> NatureOfInjuryCodes { get; set; }
        public IEnumerable<SelectListItem> AccidentStatusCodes { get; set; }
        public IEnumerable<SelectListItem> InsuranceStatusCodes { get; set; }
        public IEnumerable<SelectListItem> ThirdPartStatusCodes { get; set; }
        public IEnumerable<SelectListItem> BodyPartInjuredCodes { get; set; }
        public IEnumerable<SelectListItem> AgencyOfAccidentCodes { get; set; }
        public IEnumerable<SelectListItem> ActivityOfWorkmanCodes { get; set; }
        public IEnumerable<SelectListItem> PlaceOfOccurrenceDictionaries { get; set; }
    }
}