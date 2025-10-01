using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.E_Commerce.Dtos
{
    /// <summary>
    /// Payment request object
    /// </summary>
    public class PaymentRequestDto
    {
        // public long BpNumber { get; set; }
        
        /// <summary>
        /// Transaction currency which is required.
        /// </summary>
        [Required(ErrorMessage = "Please specify the currency.")]
        public string Currency { get; set; }
        
        // /// <summary>
        // /// The ZeePay reference number which is required
        // /// </summary>
        // [Required(ErrorMessage = "The ZeePay Reference number is required.")]
        // public string Reference { get; set; }
        
        /// <summary>
        /// The Ecocash reference number which is a required field.
        /// </summary>
        [Required(ErrorMessage = "The Ecocash reference number is required.")]
        public string Reference { get; set; }
        
        /// <summary>
        /// SsrNumber supplied from the NSSA API which is a required field
        /// </summary>
        [Required]
        [MaxLength(8, ErrorMessage = "The SsrNumber value cannot exceed 8 characters.")]
        [MinLength(8, ErrorMessage = "The SsrNumber value cannot be less than 8 characters.")]
        public string SsrNumber { get; set; }
        
        /// <summary>
        /// The amount that has been paid by the employer and the field is required.
        /// </summary>
        [Required]
        public decimal TotalPaid { get; set; }
        
        /// <summary>
        /// The month that the payment is meant for. It's a required field.
        /// </summary>
        [Required]
        public DateTime ValueDate { get; set; }
        
        /// <summary>
        /// The amount that is meant for POBS. It is a required field.
        /// </summary>
        [Required]
        public decimal PobsAmount { get; set; }
        
        /// <summary>
        /// The amount that is meant for APWCS. It is a required field.
        /// </summary>
        [Required]
        public decimal ApwcsAmount { get; set; }

        // /// <summary>
        // /// This field is meant for Ecocash payments into the NSSA API.
        // /// </summary>
        // public string BillerCode { get; set; }

        /// <summary>
        /// The date when the transaction was done. It is a required field.
        /// </summary>
        [Required]
        public DateTime DateCreated { get; set; }
        
        /// <summary>
        /// The bank from which that payment is coming from. It is a required field.
        /// </summary>
        [Required(ErrorMessage = "Source bank name is required.")]
        public string SourceBankName { get; set; }
        
        // /// <summary>
        // /// This is a value provided from the NSSA API and it is required for this payment.
        // /// </summary>
        // [Required(ErrorMessage = "POBS contract account is required.")]
        // public int PobsContractAccount { get; set; }
        
        // /// <summary>
        // /// This is a value provided from the NSSA API and it is required for this payment.
        // /// </summary>
        // [Required(ErrorMessage = "APWCS contract account is required.")]
        // public int ApwcsContractAccount { get; set; }
        
        /// <summary>
        /// The name of the bank the payment is meant to go. It is also a required field.
        /// </summary>
        [Required(ErrorMessage = "The destination bank name is required.")]
        public string DestinationBankName { get; set; }
        
        /// <summary>
        /// The account number from which the money is coming from and this is a required field.
        /// </summary>
        [Required(ErrorMessage = "The source bank name is required.")]
        public string SourceBankAccountNumber { get; set; }

        public string ReturnUrl { get; set; }
        
        /// <summary>
        /// The account number to which the payment is meant to go and this is a required field.
        /// </summary>
        [Required(ErrorMessage = "The destination bank account number is required.")]
        public string DestinationBankAccountNumber { get; set; }
    }
}