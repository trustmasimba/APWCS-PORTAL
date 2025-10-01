using System.Collections.Generic;
using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.FindAllAccidents
{
    public interface IFindAllAccidentsService
    {
        AccidentResponseDto FindAllAccidents(string accessToken);
    }
}