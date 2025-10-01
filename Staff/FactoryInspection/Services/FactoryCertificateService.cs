using Microsoft.AspNetCore.Http;
using Portal.Staff.FactoryInspection.Dtos;
using Portal.Staff.FactoryInspection.Services;
using System.Threading.Tasks;
using System;

public class FactoryCertificateService : IFactoryCertificateService
{
    private readonly IFactoryCertificateDataService _dataService;
    private readonly IFactorySecurityFeatureService _securityService;
    private readonly IFactoryPdfGenerationService _pdfService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public FactoryCertificateService(
        IFactoryCertificateDataService dataService,
        IFactorySecurityFeatureService securityService,
        IFactoryPdfGenerationService pdfService,
        IHttpContextAccessor httpContextAccessor)
    {
        _dataService = dataService;
        _securityService = securityService;
        _pdfService = pdfService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<FactoryCertificateViewModel> GenerateFactoryCertificateViewModel(string businessPartnerNumber)
    {
        var certificateData = await _dataService.GetFactoryCertificateData(businessPartnerNumber);
        if (certificateData == null)
        {
            throw new ArgumentException("Certificate data not found for the provided business partner number.");
        }

        var verificationCode = _securityService.GenerateFactoryVerificationCode();
        await _dataService.StoreFactoryVerificationCode(verificationCode, businessPartnerNumber);

        var request = _httpContextAccessor.HttpContext.Request;
        var baseUrl = $"{request.Scheme}://{request.Host}";

        return new FactoryCertificateViewModel
        {
            CertificateNumber = _securityService.GenerateFactoryCertificateNumber(),
            FactoryName = certificateData.FactoryName,
            FactoryAddress = certificateData.FactoryAddress,
            MaleManagement = certificateData.MaleManagement,
            FemaleManagement = certificateData.FemaleManagement,
            MaleStaff = certificateData.MaleStaff,
            FemaleStaff = certificateData.FemaleStaff,
            ValidFrom = DateTime.Now,
            ValidTo = DateTime.Now.AddYears(1),
            Conditions = "Standard factory conditions apply as per Factories and Works Act [Chapter 14:08]",
            InspectorName = certificateData.InspectedBy,
            InspectionDate = certificateData.InspectionDate,
            BusinessPartnerNumber = businessPartnerNumber,
            SSRNumber = certificateData.SSRNumber,
            MainBusinessActivity = certificateData.MainBusinessActivity,
            VerificationUrl = $"{baseUrl}/Certificate/Verify/{verificationCode}",
            DigitalStampUrl = $"{baseUrl}/Certificate/GetDigitalStamp",
            DigitalSignature = _securityService.GenerateFactoryDigitalSignature(
                $"{certificateData.FactoryName}|{certificateData.FactoryAddress}|{businessPartnerNumber}")
        };
    }

    public async Task<byte[]> GenerateFactoryPdfCertificate(string businessPartnerNumber)
    {
        var model = await GenerateFactoryCertificateViewModel(businessPartnerNumber);
        return await _pdfService.GenerateFactoryPdfFromModel(model);
    }

    public async Task<bool> VerifyFactoryCertificate(string verificationCode)
    {
        return await _dataService.VerifyFactoryCertificateCode(verificationCode);
    }

    public async Task<dynamic> GetFactoryCertificateByVerificationCode(string verificationCode)
    {
        return await _dataService.GetFactoryCertificateDetailsByVerificationCode(verificationCode);
    }
}