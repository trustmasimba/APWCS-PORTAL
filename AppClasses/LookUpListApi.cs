using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Portal.Models;
using Portal.SelectLists.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.AppClasses
{
    public class LookUpListApi
    {
        private IHttpContextAccessor _accessor;
        private readonly ApplicationSettings _applicationSettings;

        public LookUpListApi(IHttpContextAccessor accessor, ApplicationSettings applicationSettings)
        {
            _accessor = accessor;
            _applicationSettings = applicationSettings;
        }

        public async Task<List<Nationality>> GetNationalitiesAsync()
        {
            List<Nationality> result = new List<Nationality>();
            try {

                // string ApiUrl = _configuration["ApiUrl"];
                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/nationalities";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUri);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode) {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Nationality>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
                
        }

        public async Task<List<TypeOfPerson>> GetTypesOfPersonAsync()
        {
            List<TypeOfPerson> result = new List<TypeOfPerson>();
            try
            {
                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/person-types";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUri);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TypeOfPerson>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<Title>> GetTitlesAsync()
        {
            List<Title> result = new List<Title>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/titles");
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Title>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<Sex>> GetGenderAsync()
        {
            List<Sex> result = new List<Sex>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/gender");
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Sex>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<MaritalStatus>> GetMaritalStatusesAsync()
        {
            List<MaritalStatus> result = new List<MaritalStatus>();
            try
            {

                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/marital-statuses";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MaritalStatus>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<Citizenship>> GetCitizenshipsAsync()
        {
            List<Citizenship> result = new List<Citizenship>();
            try
            {

                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/citizenship";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Citizenship>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }
        public async Task<List<Country>> GetCountriesAsync()
        {
            List<Country> result = new List<Country>();
            try
            {

                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/countries");
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Country>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<City>> GetCitiesAsync()
        {
            List<City> result = new List<City>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/cities");
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<City>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<Regions>> GetRegionsAsync()
        {
            List<Regions> result = new List<Regions>();
            try
            {

                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/regions");
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Regions>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<EmploymentStatus>> GetEmploymentStatusesAsync()
        {
            List<EmploymentStatus> result = new List<EmploymentStatus>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/employment-statuses";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmploymentStatus>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<EmploymentNature>> GetEmploymentNaturesAsync()
        {
            List<EmploymentNature> result = new List<EmploymentNature>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/employment-nature";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EmploymentNature>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<Ministry>> GetMinistriesAsync()
        {
            List<Ministry> result = new List<Ministry>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/ministries";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Ministry>>(responseStr);
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public async Task<List<RelationshipType>> GetRelationshipsAsync()
        {
            List<RelationshipType> result = new List<RelationshipType>();
            List<RelationshipType> relatinList = new List<RelationshipType>();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/relationship-types";
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<RelationshipType>>(responseStr);
                        relatinList = result.Where(p => p.Code == "5" || p.Code == "7" || p.Code == "11" || p.Code == "10" || p.Code == "12").ToList();
                    }
                }
                return relatinList;
            }
            catch (Exception)
            {
                return result;
            }
        }

        public List<SelectListItem> GetYesNo()
        {
            List<SelectListItem> options = new List<SelectListItem>();
            options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
            options.Add(new SelectListItem { Value = "N", Text = "No" });
            return options;
        }
    }
}


