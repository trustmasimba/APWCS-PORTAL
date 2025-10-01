using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryCertificateVerificationResult
    {
        public bool IsValid { get; set; }
        public string CertificateNumber { get; set; }
        public string FactoryName { get; set; }
        public string BusinessPartnerNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string InspectorName { get; set; }
        public DateTime VerificationDate { get; set; }
        public string SignatureStatus { get; set; }
        public string VerificationMessage => IsValid
            ? "This certificate is valid and authentic."
            : "Warning: This certificate may not be authentic.";

    }
}
