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
using DependantDocumentDto = Portal.Services.Documents.Dtos.DependantDocumentDto;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public interface IAPWCSDocumentUploadService
    {
        Task<APWCSDocumentUploadResponseDto> UploadDocumentAsync(IFormFile file, string documentType, long bpNumber);
        Task<List<DependantDocumentDto>> ProcessUploadedDocumentsAsync(List<APWCSUploadedDocument> uploadedDocuments, long bpNumber);
        Task<APWCSDocumentUploadResponseDto> UploadDocumentWithSsnAsync(IFormFile file, string documentType, long bpNumber, string ssnNumber);
    }
}