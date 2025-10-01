using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class CardEmail
    {
        [Required(ErrorMessage = "Please specify at least one recipient.")]
        public string receiver { get; set; }

        [Required(ErrorMessage = "Send this message without a subject or text in the body?.")]
        public string subject { get; set; }

        //[Required(ErrorMessage = "Please specify at least one recipient.")]
        public string message { get; set; }

        public string sender { get; set; }
        public string password { get; set; }
    }
}