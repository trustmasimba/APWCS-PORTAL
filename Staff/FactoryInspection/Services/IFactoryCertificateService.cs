using Portal.Staff.FactoryInspection.Dtos;
using System.Threading.Tasks;

namespace Portal.Staff.FactoryInspection.Services
{
    public interface IFactoryCertificateService
    {
        Task<FactoryCertificateViewModel> GenerateFactoryCertificateViewModel(string businessPartnerNumber);
        Task<byte[]> GenerateFactoryPdfCertificate(string businessPartnerNumber);
        Task<bool> VerifyFactoryCertificate(string verificationCode);
        Task<dynamic> GetFactoryCertificateByVerificationCode(string verificationCode);

    }
}
