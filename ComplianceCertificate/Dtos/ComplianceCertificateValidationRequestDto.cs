using Portal.CustomValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Dtos
{
    public class ComplianceCertificateValidationRequestDto
    {
        [Required(ErrorMessage = "SSR Number is required")]
        [StringLength(8, ErrorMessage = "The SSR Number must be 8 characters.", MinimumLength = 8)]
        [Display(Name = "SSR Number :")]
        public string SSRnumber { get; set; }

        [Required(ErrorMessage = "Certificate number is required")]
        [StringLength(11, ErrorMessage = "The Certificate Number must be at least four(4) characters.", MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z0-9 /.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)(/.=)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [Display(Name = "Certificate Number :")]
        public string CertificateNumber { get; set; }

        
        [Required(ErrorMessage = "Verification Code is required")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(8, ErrorMessage = "The Verification Code must be 8 characters.", MinimumLength = 8)]
        [Display(Name = "Verification Code :")]
        public string SecurityCode { get; set; }
    }
}
