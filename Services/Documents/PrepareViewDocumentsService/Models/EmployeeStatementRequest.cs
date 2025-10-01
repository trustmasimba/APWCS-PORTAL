using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployeeStatementRequest
    {
        public int Year { get; set; }

        [Required(ErrorMessage = "SSR Number is requiered.")]
        [StringLength(8, ErrorMessage = "The ThumbnailPhotoFileName value cannot exceed 4 characters. ",
            MinimumLength = 8)]
        public string SSRNumber { get; set; }
    }
}