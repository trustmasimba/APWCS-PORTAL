using System;
using System.Collections.Generic;

namespace Portal.Services.Documents.GetClaimDocumentsByReason
{
    public class GetClaimDocumentsByReasonService : IGetClaimDocumentsByReasonService
    {
        public List<string> GetClaimDocumentsByReason(string reasonForClaiming)
        {
            if (reasonForClaiming.Equals("INV Invalidity"))
            {
                return new List<string>()
                {
                    "Current Bank statement (USD) ",
                    "Current Bank statement (ZWG)",
                    "Certified copy ID or Passport #1",
                    "P9/10 completed by employer/ Affidavit",
                    "Pay slips #1",
                    "Pay slips #2",
                    "Pay slips #3",
                    "P11"
                };
            }
            else if (reasonForClaiming.Equals("RTR Retirement"))
            { 
                return new List<string>()
                {
                    "Current Bank statement (USD) ",
                    "Current Bank statement (ZWG)",
                    "Certified copy ID or Passport #1",
                    "P9/10 completed by employer/ Affidavit",
                    "Pay slips #1",
                    "Pay slips #2",
                    "Pay slips #3"
                };
                
            }
            else {

                return new List<string>()
            {
                "Death Certificate/Burial Order",
                "Marriage Certificate",
                "Current Bank statement (USD)",
                "Current Bank statement (ZWG)",
                "Affidavit #1",
                "Affidavit #2",
                "Certified copy ID or Passport #1",
                "Proof of expenses",
                "P9/10 completed by employer/ Affidavit"
            };
            }
            
        }
    }
}