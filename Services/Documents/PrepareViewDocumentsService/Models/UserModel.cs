using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class UserModel
    {
        public string userId { get; set; }

        [Display(Name = "roles")] public string userRoles { get; set; }

        [Display(Name = "Name")] public string FullName { get; set; }

        [Display(Name = "Organiation")] public string Organiation { get; set; }

        [Display(Name = "ID Number")] public string IDNo { get; set; }

        [Display(Name = "User Name")] public string Usernames { get; set; }

        [Display(Name = "Email Confirmed")] public bool EmailConfirmed { get; set; }

        [Display(Name = "Phone Number")] public string PhoneNumber { get; set; }

        [Display(Name = "LockoutEnabled")] public bool LockoutEnabled { get; set; }

        [Display(Name = "Access Failed Count")]
        public int AccessFailedCount { get; set; }

        [Display(Name = "SSR Number")] public string SSRNumber { get; set; }

        [Display(Name = "Active")] public bool Active { get; set; }

        [Display(Name = "DateEntered")] public DateTime DateEntered { get; set; }
    }
}