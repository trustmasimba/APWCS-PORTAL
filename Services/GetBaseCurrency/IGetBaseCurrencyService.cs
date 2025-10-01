using System.Threading.Tasks;

namespace Portal.Services.GetBaseCurrency
{
    public interface IGetBaseCurrencyService
    {
        Task<string> GetBaseCurrency();
    }
}