using Portal.Staff.FactoryInspection.Dtos;
using System.Threading.Tasks;

namespace Portal.Staff.FactoryInspection.Services
{
    public interface IFactoryPdfGenerationService
    {
        Task<byte[]> GenerateFactoryPdfFromModel(FactoryCertificateViewModel model);
        Task<string> RenderViewToStringAsync(string viewName, object model);
    }
}
