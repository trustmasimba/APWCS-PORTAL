using System;
using Microsoft.AspNetCore.Http;

namespace Portal.Claims.Dtos
{
    public class SaveMemberClaimRequestDto
    {
        public DateTime DateOfEvent { get; set; }
        public string Address1 { get; set; } 
        public string Address2 { get; set; }
        public string Address3 { get; set; } 
        public string Address4 { get; set; }
        public string CountryCode { get; set; }
        public string TownCode { get; set; }
        public string RegionCode { get; set; }
        public string EmailAddress { get; set; }
        public string MobileNumber { get; set; } 
        public string TelephoneNumber { get; set; }
        public IFormFileCollection Files { get; set; }
            
        
    }
}