using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public interface ISubmitAccidentDetailsService
    {
        SubmitAccidentResponseDto SubmitAccidentDetails(string accessToken, AccidentRequestDto accidentRequestDto);
    }
}   