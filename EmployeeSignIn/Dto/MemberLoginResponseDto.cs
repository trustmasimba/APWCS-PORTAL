using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployeeSignIn.Dto
{
    public class MemberLoginResponseDto
    {
        public bool IsSuccess { get; set; }
        public LoginSuccess SignInSuccess { get; set; }
    }
}
