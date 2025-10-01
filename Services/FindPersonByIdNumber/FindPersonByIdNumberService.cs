using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.FindPersonByIdNumber;

public class FindPersonByIdNumberService(
    ILogger<FindPersonByIdNumberService> logger,
    IOptions<ApplicationSettings> applicationSettingsOptions) : IFindPersonByIdNumberService
{
    private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;

    public async Task<GetPersonResponseDto> FindPersonByIdNumber(string idNumber)
    {
        logger.LogInformation("Now in FindPersonByIdNumber() in the service IFindPersonByIdNumberService");
        SearchPersonRequestDto searchPersonRequestDto = new ()
        {
            SsnNumber = null,
            IdNumber = idNumber,
            MemberSsnNumber = null,
            DependantSsnNumber = null,
            BusinessPartnerNumber = null
        };

        try
        {
            using HttpClient httpClient = new ();
            
            string searchPersonRequestDtoString = JsonConvert.SerializeObject(searchPersonRequestDto);
            byte[] searchPersonRequestDtoBytes = Encoding.UTF8.GetBytes(searchPersonRequestDtoString);
            ByteArrayContent searchPersonRequestDtoArrayContent = new (searchPersonRequestDtoBytes);
            searchPersonRequestDtoArrayContent.Headers.ContentType =
                new MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = string.Concat(_applicationSettingsOptions.MemberApiUrl, "/api/v1/persons/person");

            HttpResponseMessage httpResponseMessage =
                await httpClient.PostAsync(requestUri, searchPersonRequestDtoArrayContent);
            logger.LogInformation("Searching for a Person with ID number " + idNumber);
            
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                logger.LogInformation("Successfully retrieved a Person with ID number " + idNumber);
                string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                GetPersonResponseDto getPersonResponseDto =
                    JsonConvert.DeserializeObject<GetPersonResponseDto>(responseData);

                if (getPersonResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
                {
                    return getPersonResponseDto;
                }
            }
            
            logger.LogInformation("Failed to get a Person with ID number " + idNumber);
            return new GetPersonResponseDto
            {
                PersonDto = null,
                StatusCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = "Failed to access the Person with id " + idNumber
            };
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            return new GetPersonResponseDto
            {
                PersonDto = null,
                StatusCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = "Error occurred whilst retrieving the Person with id " + idNumber
            };
        }
    }
}