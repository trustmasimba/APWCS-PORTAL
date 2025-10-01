using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Claims.Dtos
{
    public class BeneficiaryBankDropDownElements
    {
        public string ComplianceCertificateErrorList { get; set; }
        public IEnumerable<SelectListItem> BanksDropDownElements { get; set; }
        public IEnumerable<SelectListItem> CurrenciesDropDownElements { get; set; }
    }
}