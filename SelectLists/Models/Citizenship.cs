using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.SelectLists.Models
{
    public class Citizenship
    {
        [Key]
        public Int16 CitizenshipCode { get; set; }

        public string CitizenshipDescription { get; set; }

    }
}
