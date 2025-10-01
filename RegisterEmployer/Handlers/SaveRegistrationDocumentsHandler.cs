using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Portal.RegisterEmployer.Services.Save;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Handlers
{
    public class SaveRegistrationDocumentsHandler : ISaveRegistrationDocumentsHandler
    {
        private readonly ISaveRegistrationDocumentsService _saveRegistrationDocumentsService;

        public SaveRegistrationDocumentsHandler(ISaveRegistrationDocumentsService saveRegistrationDocumentsService)
        {
            _saveRegistrationDocumentsService = saveRegistrationDocumentsService;
        }
        public class DocumentDetail
        { 
        public string Filename { get; set; }
        public string DocumentType { get; set; }
        
        }
        public async Task<bool> InvokeSaveRegistrationDocumentsService(List<IFormFile> files, string documentDetails,string regionCode, string userName, string ssnNumber, string bpNumber)
        {
            List <DocumentDetail> documentDetails1 = JsonConvert.DeserializeObject<List<DocumentDetail>>(documentDetails);
            if (files != null && files.Count > 0)
            {
                int i = 0;
                while (i < files.Count)
                {
                    if (files[i].Length > 0)
                    {
                        string filename = files[i].FileName;
                        string documentTypeCode = documentDetails1.Find(documentDetail => documentDetail.Filename == filename).DocumentType;
                        await _saveRegistrationDocumentsService.InsertDocument(files[i], documentTypeCode, regionCode, userName, ssnNumber, bpNumber);
                        
                    }
                    i += 1;
                }
                return true;
            }
            return false;
        }
    }
}
