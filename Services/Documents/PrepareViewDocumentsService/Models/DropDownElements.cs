using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class DropDownElements
    {
        public IEnumerable<SelectListItem> AllCities { get; set; }
        public IEnumerable<SelectListItem> AllRegions { get; set; }
        public IEnumerable<SelectListItem> AllCountries { get; set; }
    }
}