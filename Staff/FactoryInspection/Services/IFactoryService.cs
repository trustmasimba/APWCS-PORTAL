using Microsoft.AspNetCore.Http;
using Portal.EmployerInspection.Dtos;
using Portal.Staff.FactoryInspection.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.FactoryInspection.Services
{
    public interface IFactoryService
    {
        /// <summary>
        /// Look up a factory by either:
        ///  1) a non‐empty certificate number (string), or
        ///  2) a non‐null business partner number (long).
        /// Returns a SearchFactoryResult containing:
        ///  - RowsAffected / ErrorNumber / ErrorMessage
        ///  - FactoryName, Address, TradingStatus, RegistrationYear
        ///  - FactoryCertificateNumber (string) and BusinessPartnerNumber (long?)
        /// </summary>
        Task<FactorySearchResultDto> LookupFactoryAsync(string certificateNumber, long? businessPartnerNumber);

        /// <summary>
        /// Gets all active defect items from FAC.DefectMaster using FAC.uspManageDefects
        /// </summary>
        /// <returns>List of active defect items</returns>
        Task<List<FactoryDefectItemDto>> GetActiveDefectsAsync();

        /// <summary>
        /// Inserts inspection record with defects using FAC.uspInsertInspectionFromPortal
        /// </summary>
        /// <param name="factoryInspectionRequestDto">Inspection request with all details</param>
        /// <returns>Result indicating success/failure and new inspection ID</returns>
        Task<FactoryInspectionInsertResultDto> InsertInspectionFromPortalAsync(FactoryInspectionRequestDto factoryInspectionRequestDto);

        /// <summary>
        /// Stores uploaded documents in FAC.InspectionDocuments table
        /// </summary>
        /// <param name="inspectionId">The inspection ID to link documents to</param>
        /// <param name="factoryNumber">Factory certificate number</param>
        /// <param name="businessPartner">Business partner number</param>
        /// <param name="documentFiles">List of uploaded files</param>
        /// <param name="documentNames">List of document names</param>
        /// <param name="userName">User uploading the documents</param>
        /// <returns>Result indicating success/failure</returns>
        Task<bool> StoreInspectionDocumentsAsync(int inspectionId, string factoryNumber, string businessPartner,
            List<IFormFile> documentFiles, List<string> documentNames, string userName);

        /// <summary>
        /// Gets documents for a specific inspection using new table
        /// </summary>
        /// <param name="inspectionId">The inspection ID</param>
        /// <returns>List of document information</returns>
        Task<List<FactoryInspectionDocumentInfoDto>> GetInspectionDocumentsAsync(int inspectionId);

        /// <summary>
        /// Downloads a specific document by ID
        /// </summary>
        /// <param name="documentId">Document ID</param>
        /// <returns>Document download data</returns>
        Task<FactoryDocumentDownloadDataDto> GetDocumentForDownloadAsync(int documentId);

        /// <summary>
        /// Gets existing ablution facility data from factory registration
        /// </summary>
        /// <param name="factoryNumber">Factory certificate number</param>
        /// <param name="businessPartner">Business partner number</param>
        /// <returns>Ablution facility data if found</returns>
        Task<FactoryAblutionDto> GetAblutionDataAsync(string factoryNumber, string businessPartner);

        /// <summary>
        /// Inserts or updates ablution facility data from inspection UI
        /// </summary>
        /// <param name="factoryInspectionRequestDto">Inspection request with ablution data</param>
        /// <param name="userName">User performing the action</param>
        /// <returns>Result indicating success/failure</returns>
        Task<bool> InsertAblutionFacilityFromUIAsync(FactoryInspectionRequestDto factoryInspectionRequestDto, string userName);
    }
}