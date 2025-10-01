using System;

namespace Portal.EmployerAccident.Dtos
{
    public class ValidateEmployerEmployeeResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public ValidatedEmployerEmployeeDto ValidateEmployerAndEmployee { get; set; }
    }
}