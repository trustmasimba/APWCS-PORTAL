using System;

namespace Portal.Claims.Dtos
{
    public class SpouseDetailsDto
    {
        public string Surname { get; set; }
        public string IdNumber { get; set; }
        public string Forenames { get; set; }
        public string SsnNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateOfMarriage { get; set; }
    }
}