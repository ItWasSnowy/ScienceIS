using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models.Auth
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;
    }
}
