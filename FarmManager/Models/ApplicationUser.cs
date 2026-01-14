using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Name { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }

        public string? LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<Certificate>? Certificates { get; set; }
        public List<EmploymentOffer>? EmploymentOffers { get; set; }

        public string? SignedContractPath { get; set; }

    }
}
