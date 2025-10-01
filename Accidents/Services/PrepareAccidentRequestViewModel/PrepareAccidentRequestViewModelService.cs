using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindAccidentStatusCodes;
using Portal.Accidents.Services.FindActivityOfWorkman;
using Portal.Accidents.Services.FindAgencyOfAccidentCodes;
using Portal.Accidents.Services.FindBodyPartInjuredCodes;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Accidents.Services.FindClassOfCaseCodes;
using Portal.Accidents.Services.FindCurrencyCodes;
using Portal.Accidents.Services.FindInsuranceStatusCodes;
using Portal.Accidents.Services.FindNatureOfInjuryCodes;
using Portal.Accidents.Services.FindOccupationCodes;
using Portal.Accidents.Services.FindPlaceOfOccurrenceDictionaries;
using Portal.Accidents.Services.FindRegionCodes;
using Portal.Accidents.Services.FindThirdPartStatusCodes;
using Portal.Accidents.Services.FindTypeOfAccidentCodes;
using Portal.Accidents.Services.FindUnsafeFactorCodes;
using Portal.Accidents.ViewModels;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Accidents.Services.PrepareAccidentRequestViewModel
{
    public class PrepareAccidentRequestViewModelService : IPrepareAccidentRequestViewModelService
    {
        private readonly IFindAccidentStatusCodesService _findAccidentStatusCodesService;
        private readonly IFindActivityOfWorkmanService _findActivityOfWorkmanService;
        private readonly IFindAgencyOfAccidentCodesService _findAgencyOfAccidentCodesService;
        private readonly IFindBodyPartInjuredCodesService _findBodyPartInjuredCodesService;
        private readonly IFindClaimTypesService _findClaimTypesService;
        private readonly IFindClassOfCaseCodesService _findClassOfCaseCodesService;
        private readonly IFindCurrencyCodesService _findCurrencyCodesService;
        private readonly IFindInsuranceStatusCodesService _findInsuranceStatusCodesService;
        private readonly IFindNatureOfInjuryCodesService _findNatureOfInjuryCodesService;
        private readonly IFindOccupationCodesService _findOccupationCodesService;
        private readonly IFindPlaceOfOccurrenceDictionariesService _findPlaceOfOccurrenceDictionariesService;
        private readonly IFindRegionCodesService _findRegionCodesService;
        private readonly IFindThirdPartStatusCodesService _findThirdPartStatusCodesService;
        private readonly IFindTypeOfAccidentCodesService _findTypeOfAccidentCodesService;
        private readonly IFindUnsafeFactorCodesService _findUnsafeFactorCodesService;

        public PrepareAccidentRequestViewModelService(
            IFindClaimTypesService findClaimTypesService,
            IFindRegionCodesService findRegionCodesService,
            IFindCurrencyCodesService findCurrencyCodesService,
            IFindOccupationCodesService findOccupationCodesService,
            IFindClassOfCaseCodesService findClassOfCaseCodesService,
            IFindActivityOfWorkmanService findActivityOfWorkmanService,
            IFindUnsafeFactorCodesService findUnsafeFactorCodesService,
            IFindTypeOfAccidentCodesService findTypeOfAccidentCodesService,
            IFindAccidentStatusCodesService findAccidentStatusCodesService,
            IFindNatureOfInjuryCodesService findNatureOfInjuryCodesService,
            IFindInsuranceStatusCodesService findInsuranceStatusCodesService,
            IFindBodyPartInjuredCodesService findBodyPartInjuredCodesService,
            IFindThirdPartStatusCodesService findThirdPartStatusCodesService,
            IFindAgencyOfAccidentCodesService findAgencyOfAccidentCodesService,
            IFindPlaceOfOccurrenceDictionariesService findPlaceOfOccurrenceDictionariesService)
        {
            _findClassOfCaseCodesService = findClassOfCaseCodesService;
            _findOccupationCodesService = findOccupationCodesService;
            _findClaimTypesService = findClaimTypesService;
            _findRegionCodesService = findRegionCodesService;
            _findCurrencyCodesService = findCurrencyCodesService;
            _findUnsafeFactorCodesService = findUnsafeFactorCodesService;
            _findActivityOfWorkmanService = findActivityOfWorkmanService;
            _findTypeOfAccidentCodesService = findTypeOfAccidentCodesService;
            _findAccidentStatusCodesService = findAccidentStatusCodesService;
            _findNatureOfInjuryCodesService = findNatureOfInjuryCodesService;
            _findInsuranceStatusCodesService = findInsuranceStatusCodesService;
            _findThirdPartStatusCodesService = findThirdPartStatusCodesService;
            _findBodyPartInjuredCodesService = findBodyPartInjuredCodesService;
            _findAgencyOfAccidentCodesService = findAgencyOfAccidentCodesService;
            _findPlaceOfOccurrenceDictionariesService = findPlaceOfOccurrenceDictionariesService;
        }

        public AccidentRequestViewModel prepareAccidentRequestViewModel(string accessToken,
            EmployeePrincipalMemberDto employeePrincipalMemberDto)
        {
            return new AccidentRequestViewModel
            {
                AccidentRequestDto = new AccidentRequestDto
                {
                    Region = employeePrincipalMemberDto.Region,
                    Fatal = employeePrincipalMemberDto.SsnNumber,
                    Currency = employeePrincipalMemberDto.Currency,
                    BaseSalary = employeePrincipalMemberDto.BaseSalary,
                    Occupation = employeePrincipalMemberDto.Occupation,
                    ContributorBPNumber = employeePrincipalMemberDto.BpNumber,
                    DateOfAccident = employeePrincipalMemberDto.DateOfAccident,
                    TimeOfAccident = employeePrincipalMemberDto.TimeOfAccident,
                    MaritalStatus = employeePrincipalMemberDto.MaritalStatusCode,
                    EmployerBPNumber = long.Parse(employeePrincipalMemberDto.LastEmployer)
                },
                ClaimTypes = _findClaimTypesService.FindEventTypes(accessToken),
                RegionCodes = _findRegionCodesService.FindRegionCodes(accessToken),
                CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken),
                ClassOfCaseCodes = _findClassOfCaseCodesService.FindClassOfCaseCodes(accessToken),
                UnsafeFactorCodes = _findUnsafeFactorCodesService.FindUnsafeFactorCodes(accessToken),
                ActivityOfWorkmanCodes = _findActivityOfWorkmanService.FindActivityOfWorkman(accessToken),
                AccidentStatusCodes = _findAccidentStatusCodesService.FindAccidentStatusCodes(accessToken),
                NatureOfInjuryCodes = _findNatureOfInjuryCodesService.FindNatureOfInjuryCodes(accessToken),
                TypeOfAccidentCodes = _findTypeOfAccidentCodesService.FindTypeOfAccidentCodes(accessToken),
                PlaceOfOccurrenceDictionaries =
                    _findPlaceOfOccurrenceDictionariesService.FindPlaceOfOccurrenceDictionaries(accessToken),
                BodyPartInjuredCodes = _findBodyPartInjuredCodesService.FindBodyPartInjuredCodes(accessToken),
                InsuranceStatusCodes = _findInsuranceStatusCodesService.FindInsuranceStatusCodes(accessToken),
                ThirdPartStatusCodes = _findThirdPartStatusCodesService.FindThirdPartStatusCodes(accessToken),
                AgencyOfAccidentCodes = _findAgencyOfAccidentCodesService.FindAgencyOfAccidentCodes(accessToken)
            };
        }
    }
}