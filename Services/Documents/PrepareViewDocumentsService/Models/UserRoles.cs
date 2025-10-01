using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class UserRoles
    {
        [Display(Name = "Roles")] public SelectList RoleSelectList { get; set; }

        [Display(Name = "User ID")] public string UserId { get; set; }

        [Display(Name = "Role")] public string RoleId { get; set; }

        [Display(Name = "Name")] public string FullName { get; set; }

        [Display(Name = "Organiation")] public string Organiation { get; set; }

        [Display(Name = "ID Number")] public string IDNo { get; set; }

        [Display(Name = "User Name")] public string Usernames { get; set; }
    }
}