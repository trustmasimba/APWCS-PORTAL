using System;
using System.Collections.Generic;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Dtos
{
    public class CreateHtmlStringDto
    {
        public string Company { get; set; }
        public string WcifRate { get; set; }
        public string SsrNumber { get; set; }
        public DateTime EndDate { get; set; }
        public string AddressOne { get; set; }
        public string AddressTwo { get; set; }
        public string AddressFour { get; set; }
        public DateTime StartDate { get; set; }
        public string IndustryCode { get; set; }
        public string AddressThree { get; set; }
        public List<Account> Accounts { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}