using System;
using System.Threading.Tasks;
using Portal.Services.GetMaximumInsurableEarnings.Dtos;

namespace Portal.Services.GetMaximumInsurableEarnings
{
    public interface IGetMaximumInsurableEarningsService    
    {
        Task<MaximumInsurableEarningsResponseDto> GetMaximumInsurableEarnings(DateTime valueDate, string currency);
    }
}