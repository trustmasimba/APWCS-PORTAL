using System;
using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.GetLateSubmissionAmount
{
    public interface IGetLateSubmissionAmountService
    {
        AccidentRequestDto GetLateSubmissionAmount(string accessToken, AccidentRequestDto accidentRequestDto);
    }
}