using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.EventTypes.Dtos;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.Regions.Dtos;
using System.Collections.Generic;

namespace Portal.Accidents.Dtos
{
    public class APWCSDisplayPrincipalMemberDetailsViewModel
    {
        public FindPrincipalMemberResponseDto FindPrincipalMemberResponseDto { get; set; }
        public IEnumerable<SelectListItem> Regions { get; set; }
        public IEnumerable<SelectListItem> EventTypes { get; set; }
        public IEnumerable<SelectListItem> CurrencyCodes { get; set; }
        public IEnumerable<SelectListItem> OccupationCodes { get; set; }

        public IEnumerable<SelectListItem> TypeOfAccidentCodes { get; set; }
        public IEnumerable<SelectListItem> BodyPartInjuredCodes { get; set; }
        public IEnumerable<SelectListItem> PlaceOfOccurrenceDictionaries { get; set; }
        public IEnumerable<SelectListItem> AgencyOfAccidentCodes { get; set; }
        public IEnumerable<SelectListItem> UnsafeFactorCodes { get; set; }
        public IEnumerable<SelectListItem> NatureOfInjuryCodes { get; set; }
        public IEnumerable<SelectListItem> CauseOfClaimOptions { get; set; }
        public IEnumerable<SelectListItem> AllCities { get; set; }
        public IEnumerable<SelectListItem> AllCountries { get; set; }

        // Add this for accident details
        public APWCSAccidentDetailsDto AccidentDetails { get; set; }
        public APWCSAccidentDescriptionDto AccidentDescription { get; set; }

        public IFormFile WCIF14 { get; set; }
        public IFormFile BirthCertificate { get; set; }
        public IFormFile NationalId { get; set; }
        public IFormFile PaySlip { get; set; }
        public IFormFile BankStatement { get; set; }
        public IFormFile PoliceReport { get; set; }
        public IFormFile MarriageCertificate { get; set; }
        public IFormFile DeathCertificate { get; set; }

    }
}