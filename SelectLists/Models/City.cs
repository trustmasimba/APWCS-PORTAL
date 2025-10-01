using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class City
    {
        [Key]
        public Int32 CityCode { get; set; }
        public string CityName { get; set; }
    }
}
