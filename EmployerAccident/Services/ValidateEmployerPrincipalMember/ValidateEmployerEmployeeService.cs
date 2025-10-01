using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Areas.Identity.Data;
using Portal.EmployerAccident.Dtos;
using Portal.EmployerDetails.Services.Find;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.EmployerAccident.Services.ValidateEmployerPrincipalMember
{
    public class ValidateEmployerEmployeeService : IValidateEmployerEmployeeService
    {
        private readonly IOptions<UrlSettings> _urlSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly ILogger<ValidateEmployerEmployeeService> _logger;
        
        public ValidateEmployerEmployeeService(
            IOptions<UrlSettings> urlSettings,
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager,
            IFindEmployerServices findEmployerServices,
            ILogger<ValidateEmployerEmployeeService> logger)
        {
            _logger = logger;
            _userManager = userManager;
            _urlSettings = urlSettings;
            _httpContextAccessor = httpContextAccessor;
            _findEmployerServices = findEmployerServices;
        }
        
        public async Task<RelatedToEmployerDto> ValidateEmployerEmployee(FindPrincipalMemberResponseDto principalMemberResponseDto)
        {
            string validateEmployerPrincipalUrl =
                string.Concat(_urlSettings.Value.ApiUrl, "/api/v1/accidents/employer-employee-validations");

            ClaimsPrincipal claimsPrincipal = _httpContextAccessor.HttpContext.User;
            ApplicationUser applicationUser = _userManager.GetUserAsync(claimsPrincipal).Result;

            ValidateEmployerEmployeeRequestDto validateEmployerEmployeeRequestDto = new()
            {
                EmployerSsrNumber = applicationUser.SSRNumber,
                EmployeeIdNumber = principalMemberResponseDto.PrincipalMemberDetails.IdNumber.ToUpper()
            };

            HttpClientHandler clientHandler = new()
            {
                ServerCertificateCustomValidationCallback = (
                    sender,
                    cert,
                    chain, sslPolicyErrors) => true
            };

            using (HttpClient httpClient = new (clientHandler))
            {
                string serializedEmployerEmployeeRequestDto =
                    JsonConvert.SerializeObject(validateEmployerEmployeeRequestDto);
                
                byte[] serializedEmployerEmployeeRequestDtoBytes =
                    Encoding.UTF8.GetBytes(serializedEmployerEmployeeRequestDto);
                
                ByteArrayContent byteArrayContent = new(serializedEmployerEmployeeRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                
                try
                {
                    HttpResponseMessage httpResponseMessage =
                        httpClient.PostAsync(validateEmployerPrincipalUrl, byteArrayContent).Result;

                    if (!httpResponseMessage.IsSuccessStatusCode) 
                        throw new Exception("Unable to get content");
                    
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    ValidateEmployerEmployeeResponseDto validateEmployerEmployeeResponseDto =
                        JsonConvert.DeserializeObject<ValidateEmployerEmployeeResponseDto>(responseData);

                    return new RelatedToEmployerDto
                    {
                        EmployerOrganisationName = applicationUser.Organisation,
                        ErrorMessage = validateEmployerEmployeeResponseDto.ResponseMessage,
                        EmployeeIdNumber = validateEmployerEmployeeRequestDto.EmployeeIdNumber,
                        IsRelatedToEmployer = validateEmployerEmployeeResponseDto.StatusCode == StatusCodes.Status200OK
                    }; 
                }
                catch (Exception exception)
                {
                    throw new Exception("Unable to get content");
                }
            }
        }
    }
}