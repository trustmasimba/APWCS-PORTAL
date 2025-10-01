using Portal.Staff.WifiRequest.Dtos;
using System.Threading.Tasks;

namespace Portal.Staff.WifiRequest.Services.Save
{
    public interface ISaveWifiRequestService
    {
        Task<bool> SaveWifiRequestAsync(WifiRequestDto req);
    }
}
