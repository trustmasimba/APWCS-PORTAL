using System.Threading.Tasks;
using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.FindAllEmployerAccidents
{
    public interface IFindAllEmployerAccidentsService
    {
        Task<AccidentResponseDto> FindAllAccidents(string employerSsrNumber);
    }
}