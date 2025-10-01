using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using System.Linq;
using Portal.Accidents.Dtos;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public class APWCSDocumentUploadService : IAPWCSDocumentUploadService
    {
        private readonly ILogger<APWCSDocumentUploadService> _logger;
        private readonly ApplicationSettings _applicationSettings;

        public APWCSDocumentUploadService(
            ILogger<APWCSDocumentUploadService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public async Task<APWCSDocumentUploadResponseDto> UploadDocumentAsync(IFormFile file, string documentType, long bpNumber)
        {
            _logger.LogInformation("Uploading document of type: {DocumentType} for BP: {BpNumber}", documentType, bpNumber);

            try
            {
                if (file == null || file.Length == 0)
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "File is empty or null"
                    };
                }

                // Validate file size (max 2MB)
                if (file.Length > 2 * 1024 * 1024)
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "File size should not exceed 2MB"
                    };
                }

                // Validate file type
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "Only PDF, JPG, and PNG files are allowed"
                    };
                }

                using var httpClient = new HttpClient();
                using var formData = new MultipartFormDataContent();

                // Add file content
                using var fileStream = file.OpenReadStream();
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                formData.Add(fileContent, "file", file.FileName);

                // Add metadata
                formData.Add(new StringContent(documentType), "documentType");
                formData.Add(new StringContent(bpNumber.ToString()), "bpNumber");
                formData.Add(new StringContent("APWCS"), "schemeType");

                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/dependant-documents";

                var response = await httpClient.PostAsync(requestUri, formData);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var uploadResult = JsonConvert.DeserializeObject<APWCSDocumentUploadResponseDto>(responseContent);

                    _logger.LogInformation("Document uploaded successfully: {FileName}", file.FileName);
                    return uploadResult;
                }
                else
                {
                    _logger.LogError("Document upload failed with status code: {StatusCode}", response.StatusCode);
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = $"Upload failed with status code: {response.StatusCode}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while uploading document: {Message}", ex.Message);
                return new APWCSDocumentUploadResponseDto
                {
                    Success = false,
                    Message = "An error occurred while uploading the document"
                };
            }
        }

        public async Task<List<Portal.Services.Documents.Dtos.DependantDocumentDto>> ProcessUploadedDocumentsAsync(List<APWCSUploadedDocument> uploadedDocuments, long bpNumber)
        {
            var dependantDocuments = new List<Portal.Services.Documents.Dtos.DependantDocumentDto>();

            foreach (var uploadedDoc in uploadedDocuments)
            {
                if (uploadedDoc.File != null && uploadedDoc.File.Length > 0)
                {
                    var uploadResult = await UploadDocumentAsync(uploadedDoc.File, uploadedDoc.DocumentType, bpNumber);

                    if (uploadResult.Success)
                    {
                        dependantDocuments.Add(new Portal.Services.Documents.Dtos.DependantDocumentDto
                        {
                            DocumentType = uploadedDoc.DocumentType,
                            FileName = uploadedDoc.File.FileName,
                            // Map to existing properties in DependantDocumentDto
                            DateUploaded = DateTime.Now, // Use DateUploaded instead of UploadDate
                            // FilePath property doesn't exist in DependantDocumentDto - you may need to store this differently
                            // DocumentSequence property doesn't exist - you may need to add it or use another property
                            BusinessPartnerNumber = bpNumber,
                            // Set other required properties
                            Username = "PORTAL", // Or get from current user
                            RegionCode = "default", // Set appropriate region code
                            FileExtension = Path.GetExtension(uploadedDoc.File.FileName),
                            SourceModule = "APWCS"
                        });
                    }
                }
            }

            return dependantDocuments;
        }

        // Add this new method to your service interface and implementation
        public async Task<APWCSDocumentUploadResponseDto> UploadDocumentWithSsnAsync(IFormFile file, string documentType, long bpNumber, string ssnNumber)
        {
            _logger.LogInformation("Uploading document of type: {DocumentType} for BP: {BpNumber} with SSN: {SsnNumber}",
                documentType, bpNumber, string.IsNullOrEmpty(ssnNumber) ? "Not provided" : "****");

            try
            {
                if (file == null || file.Length == 0)
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "File is empty or null"
                    };
                }

                // Validate file size (max 2MB)
                if (file.Length > 2 * 1024 * 1024)
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "File size should not exceed 2MB"
                    };
                }

                // Validate file type
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = "Only PDF, JPG, and PNG files are allowed"
                    };
                }

                // Read file content as base64
                string fileContentBase64;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileContentBase64 = Convert.ToBase64String(memoryStream.ToArray());
                }

                // Create the document object according to API specification
                var document = new
                {
                    ssnNumber = ssnNumber ?? string.Empty, // Use the SSN number passed from controller
                    businessPartnerNumber = bpNumber,
                    fileName = file.FileName,
                    username = "PORTAL", // Or get from current user
                    reference = Guid.NewGuid().ToString(), // Generate a unique reference
                    deletedBy = string.Empty,
                    verifiedBy = string.Empty,
                    regionCode = "default", // Set appropriate region code
                    fileContent = fileContentBase64, // Base64 encoded content
                    documentType = documentType,
                    documentName = Path.GetFileNameWithoutExtension(file.FileName),
                    sourceModule = "APWCS",
                    fileExtension = fileExtension.Replace(".", ""),
                    documentNotes = $"Uploaded via Portal on {DateTime.Now}",
                    dateDeleted = (DateTime?)null,
                    dateUploaded = DateTime.Now,
                    dateVerified = (DateTime?)null,
                    cancellationReason = string.Empty
                };

                // Wrap in array as expected by API
                var documentsArray = new[] { document };

                using var httpClient = new HttpClient();
                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/dependant-documents";

                // Serialize to JSON
                var jsonContent = JsonConvert.SerializeObject(documentsArray);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(requestUri, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Document uploaded successfully: {FileName}. Response: {Response}",
                        file.FileName, responseContent);

                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = true,
                        Message = "Document uploaded successfully"
                    };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Document upload failed with status code: {StatusCode}. Error: {Error}",
                        response.StatusCode, errorContent);

                    return new APWCSDocumentUploadResponseDto
                    {
                        Success = false,
                        Message = $"Upload failed: {response.StatusCode} - {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while uploading document: {Message}", ex.Message);
                return new APWCSDocumentUploadResponseDto
                {
                    Success = false,
                    Message = $"An error occurred while uploading the document: {ex.Message}"
                };
            }
        }
    }
    }
