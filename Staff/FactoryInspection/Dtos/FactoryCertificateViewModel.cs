using System;
using System.Reflection;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryCertificateViewModel
    {
        public string CertificateNumber { get; set; }
        public string FactoryName { get; set; }
        public string FactoryAddress { get; set; }
        public int MaleManagement { get; set; }
        public int FemaleManagement { get; set; }
        public int MaleStaff { get; set; }
        public int FemaleStaff { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string Conditions { get; set; }
        public string InspectorName { get; set; }
        public DateTime InspectionDate { get; set; }
        public string BusinessPartnerNumber { get; set; }
        public string SSRNumber { get; set; }
        public string MainBusinessActivity { get; set; }

        
        public string VerificationUrl { get; set; }
        public string DigitalStampUrl { get; set; }
        
         public string DigitalSignature { get; set; }
        public string LegalName { get; set; }
        public string TradeName { get; set; }

    }
}
