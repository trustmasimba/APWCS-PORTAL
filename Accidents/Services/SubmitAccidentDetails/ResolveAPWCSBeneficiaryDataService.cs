using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Claims.Services.ResolveBeneficiaryData;
using System;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public class ResolveAPWCSBeneficiaryDataService : IResolveAPWCSBeneficiaryDataService
    {
        public ResolvedBeneficiaryResponse ResolveAPWCSBeneficiaryData(string beneficiaryDetails)
        {
            try
            {
                // Deserialize the simple APWCS structure
                var apwcsBeneficiary = JsonConvert.DeserializeObject<APWCSBeneficiaryDto>(beneficiaryDetails);

                return new ResolvedBeneficiaryResponse
                {
                    ClaimType = apwcsBeneficiary.claimType,
                    BeneficiaryBusinessPartnerNumber = apwcsBeneficiary.beneficiaryBusinessPartnerNumber,
                    BeneficiaryIdNumber = apwcsBeneficiary.beneficiaryIdNumber,
                    BeneficiaryMobileNumber = apwcsBeneficiary.beneficiaryMobileNumber
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error resolving APWCS beneficiary data", ex);
            }
        }
    }
}