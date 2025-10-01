using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using QRCoder;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Drawing;
using Portal.Staff.FactoryInspection.Dtos;
using System.Linq;
using Microsoft.Data.SqlClient;

public class GenerateFactoryCertificateController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly IConverter _pdfConverter;
    private readonly ICompositeViewEngine _viewEngine;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly IModelMetadataProvider _metadataProvider;

    public GenerateFactoryCertificateController(
        IConfiguration configuration,
        IConverter pdfConverter,
        ICompositeViewEngine viewEngine,
        ITempDataProvider tempDataProvider,
        IModelMetadataProvider metadataProvider)
    {
        _configuration = configuration;
        _pdfConverter = pdfConverter;
        _viewEngine = viewEngine;
        _tempDataProvider = tempDataProvider;
        _metadataProvider = metadataProvider;
    }

    [HttpGet]
    public async Task<IActionResult> GenerateFactoryCertificate(string businessPartnerNumber)
    {
        try
        {
            // Call your stored procedure to get data
            var certificateData = await GetFactoryCertificateData(businessPartnerNumber);

            if (certificateData == null)
            {
                return NotFound("Certificate data not found for the provided business partner number.");
            }

            // Generate verification code and store it (you should implement this storage)
            var verificationCode = GenerateFactoryVerificationCode();
            await StoreFactoryVerificationCode(verificationCode, businessPartnerNumber);

            // Create view model
            var model = new FactoryCertificateViewModel
            {
                CertificateNumber = GenerateFactoryCertificateNumber(),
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
                VerificationUrl = $"{Request.Scheme}://{Request.Host}/Certificate/Verify/{verificationCode}",
                DigitalStampUrl = $"{Request.Scheme}://{Request.Host}/images/nssa-stamp.png",
                // Generate digital signature for important fields
                DigitalSignature = GenerateFactoryDigitalSignature($"{certificateData.FactoryName}|{certificateData.FactoryAddress}|{businessPartnerNumber}")
            };

            return View("Certificate", model);
        }
        catch (Exception ex)
        {
            // Log the error
            return StatusCode(500, $"An error occurred while generating the certificate: {ex.Message}");
        }
    }

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(string businessPartnerNumber)
    {
        try
        {
            // Get the model data
            var model = await GetFactoryCertificateViewModel(businessPartnerNumber);

            if (model == null)
            {
                return NotFound();
            }

            // Render the view to HTML
            string htmlContent = await RenderViewToStringAsync("Certificate", model);

            // Convert to PDF
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = $"Factory Certificate - {model.CertificateNumber}"
                },
                Objects = {
                    new ObjectSettings() {
                        PagesCount = true,
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8" },
                        HeaderSettings = {
                            FontSize = 9,
                            Right = "Page [page] of [toPage]",
                            Line = true,
                            Spacing = 2
                        },
                        FooterSettings = {
                            FontSize = 8,
                            Center = $"Certificate ID: {model.CertificateNumber} | Generated on: {DateTime.Now:yyyy-MM-dd}",
                            Line = true,
                            Spacing = 2
                        }
                    }
                }
            };

            byte[] pdf = _pdfConverter.Convert(doc);
            return File(pdf, "application/pdf", $"FactoryCertificate_{model.CertificateNumber}.pdf");
        }
        catch (Exception ex)
        {
            // Log the error
            return StatusCode(500, $"An error occurred while generating PDF: {ex.Message}");
        }
    }

    [HttpGet]
    public IActionResult GenerateQRCode(string url)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return BadRequest("URL is required for QR code generation.");
            }

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.H);
            BitmapByteQRCode qrCode = new BitmapByteQRCode(qrCodeData);
            byte[] qrCodeAsBitmapByteArr = qrCode.GetGraphic(20);

            using (var ms = new MemoryStream(qrCodeAsBitmapByteArr))
            {
                return File(ms.ToArray(), "image/png");
            }
        }
        catch (Exception ex)
        {
            // Log the error
            return StatusCode(500, $"An error occurred while generating QR code: {ex.Message}");
        }
    }

    [HttpGet]
    public async Task<IActionResult> VerifyFactoryCertificate(string verificationCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(verificationCode))
            {
                return BadRequest("Verification code is required.");
            }

            // Get certificate details from database
            var certificateInfo = await GetFullCertificateDetailsByVerificationCode(verificationCode);

            if (certificateInfo == null)
            {
                return NotFound("Certificate not found or verification code is invalid.");
            }

            // Verify digital signature
            var signatureValid = VerifyFactoryDigitalSignature(
                certificateInfo.DigitalSignature,
                $"{certificateInfo.FactoryName}|{certificateInfo.FactoryAddress}|{certificateInfo.BusinessPartnerNumber}"
            );

            // Prepare view model
            var viewModel = new FactoryCertificateVerificationResult
            {
                IsValid = signatureValid,
                CertificateNumber = certificateInfo.CertificateNumber,
                FactoryName = certificateInfo.FactoryName,
                BusinessPartnerNumber = certificateInfo.BusinessPartnerNumber,
                IssueDate = certificateInfo.IssueDate,
                ValidFrom = certificateInfo.ValidFrom,
                ValidTo = certificateInfo.ValidTo,
                InspectorName = certificateInfo.InspectorName,
                VerificationDate = DateTime.Now,
                SignatureStatus = signatureValid ? "Valid" : "Invalid"
            };

            // Log verification attempt
            await LogVerificationAttempt(verificationCode, signatureValid);

            return View("VerificationResult", viewModel);
        }
        catch (Exception ex)
        {
            // Log the error
            return StatusCode(500, $"An error occurred while verifying certificate: {ex.Message}");
        }
    }

    private async Task<dynamic> GetFullCertificateDetailsByVerificationCode(string verificationCode)
    {
        using (var connection = new SqlConnection(_configuration.GetConnectionString("NPDbContextConnection")))
        {
            var sql = @"
            SELECT 
                cv.VerificationCode, cv.CertificateNumber, cv.IssueDate,
                i.FactoryName, i.FactoryAddress, i.BusinessPartner,
                i.MaleManagement, i.FemaleManagement, i.MaleStaff, i.FemaleStaff,
                i.InspectedBy AS InspectorName, i.InspectionDate,
                i.ValidFrom, i.ValidTo, i.DigitalSignature
            FROM FAC.FactoryCertificateVerifications cv
            JOIN [NPD].[FAC].[tblInspectionsFromPortal] i ON cv.BusinessPartnerNumber = i.BusinessPartner
            WHERE cv.VerificationCode = @VerificationCode";

            return await connection.QueryFirstOrDefaultAsync(sql, new { VerificationCode = verificationCode });
        }
    }

    private bool VerifyFactoryDigitalSignature(string signature, string originalData)
    {
        try
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                var deformatter = new RSAPKCS1SignatureDeformatter(rsa);
                deformatter.SetHashAlgorithm("SHA256");

                byte[] data = Encoding.UTF8.GetBytes(originalData);
                byte[] hash = SHA256.Create().ComputeHash(data);
                byte[] signatureBytes = Convert.FromBase64String(signature);

                return deformatter.VerifySignature(hash, signatureBytes);
            }
        }
        catch
        {
            return false;
        }
    }

    private async Task LogVerificationAttempt(string verificationCode, bool isValid)
    {
        using (var connection = new SqlConnection(_configuration.GetConnectionString("NPDbContextConnection")))
        {
            await connection.ExecuteAsync(
                @"INSERT INTO FAC.FactoryCertificateVerificationLogs 
              (VerificationCode, VerificationDate, IsValid, IPAddress) 
              VALUES (@VerificationCode, @VerificationDate, @IsValid, @IPAddress)",
                new
                {
                    VerificationCode = verificationCode,
                    VerificationDate = DateTime.Now,
                    IsValid = isValid,
                    IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                });
        }
    }

    [HttpGet]
    public IActionResult GetDigitalStamp()
    {
        try
        {
            // In production, you might want to:
            // 1. Use a stored image with security features
            // 2. Generate a dynamic stamp with current date
            // 3. Apply additional security features

            // For this example, we'll generate a simple stamp image
            var stampImage = GenerateFactoryDynamicStampImage();
            return File(stampImage, "image/png");
        }
        catch (Exception ex)
        {
            // Log the error
            return StatusCode(500, $"An error occurred while generating digital stamp: {ex.Message}");
        }
    }

    #region Private Methods

    private async Task<dynamic> GetFactoryCertificateData(string businessPartnerNumber)
    {
        using (var connection = new Microsoft.Data.SqlClient.SqlConnection(_configuration.GetConnectionString("NPDbContextConnection")))
        {
            var result = await connection.QueryAsync("[FAC].[UspGerateFactoryCerticate]",
                new { BusinessPartnerNumber = businessPartnerNumber },
                commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }

    private async Task<FactoryCertificateViewModel> GetFactoryCertificateViewModel(string businessPartnerNumber)
    {
        var certificateData = await GetFactoryCertificateData(businessPartnerNumber);

        if (certificateData == null)
        {
            return null;
        }

        var verificationCode = GenerateFactoryVerificationCode();
        await StoreFactoryVerificationCode(verificationCode, businessPartnerNumber);

        return new FactoryCertificateViewModel
        {
            CertificateNumber = GenerateFactoryCertificateNumber(),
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
            VerificationUrl = $"{Request.Scheme}://{Request.Host}/Certificate/Verify/{verificationCode}",
            DigitalStampUrl = $"{Request.Scheme}://{Request.Host}/Certificate/GetDigitalStamp",
            DigitalSignature = GenerateFactoryDigitalSignature($"{certificateData.FactoryName}|{certificateData.FactoryAddress}|{businessPartnerNumber}")
        };
    }

    private string GenerateFactoryCertificateNumber()
    {
        return $"FC-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }

    private string GenerateFactoryVerificationCode()
    {
        return Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16).ToUpper();
    }

    private async Task StoreFactoryVerificationCode(string verificationCode, string businessPartnerNumber)
    {
        // Implement your storage logic here
        // This should store the verification code in your database with the certificate details
        // Example:
        using (var connection = new SqlConnection(_configuration.GetConnectionString("NPDbContextConnection")))
        {
            await connection.ExecuteAsync(
                "INSERT INTO FAC.FactoryCertificateVerifications (VerificationCode, BusinessPartnerNumber, CertificateNumber, IssueDate) " +
                "VALUES (@VerificationCode, @BusinessPartnerNumber, @CertificateNumber, @IssueDate)",
                new
                {
                    VerificationCode = verificationCode,
                    BusinessPartnerNumber = businessPartnerNumber,
                    CertificateNumber = GenerateFactoryCertificateNumber(),
                    IssueDate = DateTime.Now
                });
        }
    }

    private dynamic GetFactoryCertificateByVerificationCode(string verificationCode)
    {
        // Implement your verification code lookup
        using (var connection = new Microsoft.Data.SqlClient.SqlConnection(_configuration.GetConnectionString("NPDbContextConnection")))
        {
            return connection.QueryFirstOrDefault(
                "SELECT * FROM FAC.FactoryCertificateVerifications WHERE VerificationCode = @VerificationCode",
                new { VerificationCode = verificationCode });
        }
    }

    private string GenerateFactoryDigitalSignature(string content)
    {
        // In production, use a proper certificate from your certificate store
        // This is a simplified example for demonstration

        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            try
            {
                var formatter = new RSAPKCS1SignatureFormatter(rsa);
                formatter.SetHashAlgorithm("SHA256");

                byte[] data = Encoding.UTF8.GetBytes(content);
                byte[] hash = SHA256.Create().ComputeHash(data);

                byte[] signature = formatter.CreateSignature(hash);
                return Convert.ToBase64String(signature);
            }
            finally
            {
                rsa.PersistKeyInCsp = false;
            }
        }
    }

    private byte[] GenerateFactoryDynamicStampImage()
    {
        // Create a simple stamp image with text and border
        using (var bitmap = new Bitmap(300, 150))
        using (var graphics = Graphics.FromImage(bitmap))
        using (var memStream = new MemoryStream())
        {
            // Set background
            graphics.Clear(Color.White);

            // Draw border
            using (var pen = new Pen(Color.Red, 3))
            {
                graphics.DrawRectangle(pen, 5, 5, bitmap.Width - 10, bitmap.Height - 10);
            }

            // Draw text
            using (var font = new Font("Arial", 12, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                graphics.DrawString("NSSA ZIMBABWE", font, brush, new PointF(70, 30));
                graphics.DrawString("OFFICIAL STAMP", font, brush, new PointF(70, 60));
                graphics.DrawString(DateTime.Now.ToString("dd-MMM-yyyy"), font, brush, new PointF(70, 90));
            }

            // Save to memory stream
            bitmap.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
            return memStream.ToArray();
        }
    }

    private async Task<string> RenderViewToStringAsync(string viewName, object model)
    {
        if (string.IsNullOrEmpty(viewName))
        {
            viewName = ControllerContext.ActionDescriptor.ActionName;
        }

        ViewData.Model = model;

        using (var writer = new StringWriter())
        {
            var viewResult = _viewEngine.FindView(ControllerContext, viewName, false);

            if (viewResult.View == null)
            {
                throw new ArgumentNullException($"{viewName} does not match any available view");
            }

            var viewContext = new ViewContext(
                ControllerContext,
                viewResult.View,
                ViewData,
                TempData,
                writer,
                new HtmlHelperOptions());

            await viewResult.View.RenderAsync(viewContext);

            return writer.ToString();
        }
    }

}
#endregion