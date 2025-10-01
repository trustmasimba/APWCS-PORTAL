using System.Threading.Tasks;

namespace Portal.Claims.Services.ResolveBeneficiaryData;

public interface IResolveBeneficiaryDataService
{
    ResolvedBeneficiaryResponse ResolveBeneficiaryData(string beneficiaryDetails);
}
