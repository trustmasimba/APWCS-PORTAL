using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace Portal.Accidents.Dtos
{ 
public class APWCSSupportingDocumentsViewModel
{
    [Required(ErrorMessage = "WCIF14 Form is required")]
    public IFormFile WCIF14 { get; set; }
    public string WCIF14FileName { get; set; }

    [Required(ErrorMessage = "Birth Certificate is required")]
    public IFormFile BirthCertificate { get; set; }
    public string BirthCertificateFileName { get; set; }

    [Required(ErrorMessage = "National ID is required")]
    public IFormFile NationalId { get; set; }
    public string NationalIdFileName { get; set; }

    [Required(ErrorMessage = "Pay Slip is required")]
    public IFormFile PaySlip { get; set; }
    public string PaySlipFileName { get; set; }

    [Required(ErrorMessage = "Bank Statement is required")]
    public IFormFile BankStatement { get; set; }
    public string BankStatementFileName { get; set; }

    public IFormFile PoliceReport { get; set; }
    public string PoliceReportFileName { get; set; }

    public IFormFile MarriageCertificate { get; set; }
    public string MarriageCertificateFileName { get; set; }

    public IFormFile DeathCertificate { get; set; }
    public string DeathCertificateFileName { get; set; }
}
}