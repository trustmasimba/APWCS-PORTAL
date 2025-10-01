using System.Threading.Tasks;

namespace Portal.Staff.FactoryInspection.Services
{
    public interface IFactoryCertificateDataService
    {

        Task<dynamic> GetFactoryCertificateData(string businessPartnerNumber);
        Task StoreFactoryVerificationCode(string verificationCode, string businessPartnerNumber);
        Task<bool> VerifyFactoryCertificateCode(string verificationCode);
        Task<dynamic> GetFactoryCertificateDetailsByVerificationCode(string verificationCode);
    }
}
