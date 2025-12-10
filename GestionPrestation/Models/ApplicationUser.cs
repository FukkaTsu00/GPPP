using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GestionPrestation.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Custom Fields
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        // Helper property
        public string FullName => $"{FirstName} {LastName}";

        // Add other navigation properties here
    }
}