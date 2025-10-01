using Portal.Staff.WifiRequest.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.WifiRequest.Services.Find
{
    public interface IFindWifiRequestsService
    {
        Task<List<WifiPasswordRequestDto>> GetWifiRequestsByRequestorAsync(GetWifiPasswordRequestsDto req);
    }
}
