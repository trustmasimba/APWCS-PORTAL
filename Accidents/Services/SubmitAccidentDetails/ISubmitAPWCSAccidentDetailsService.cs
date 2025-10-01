using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public interface ISubmitAPWCSAccidentDetailsService
    {
        SubmitAccidentResponseDto SubmitAPWCSAccidentDetails(AccidentRequestDto accidentRequestDto);
    }
}