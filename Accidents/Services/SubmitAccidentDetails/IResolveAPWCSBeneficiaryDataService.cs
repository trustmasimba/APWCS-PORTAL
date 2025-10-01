using Portal.Claims.Services.ResolveBeneficiaryData;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public interface IResolveAPWCSBeneficiaryDataService
    {
        ResolvedBeneficiaryResponse ResolveAPWCSBeneficiaryData(string beneficiaryDetails);
    }
}
