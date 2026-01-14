using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmManager.Models
{
    public class ApplicationEmployee
    {
        [Key]
        public int Id { get; set; }

        public string IdentityUserId { get; set; } // Foreign key to IdentityUser

        [ForeignKey("IdentityUserId")]
        public ApplicationUser IdentityUser { get; set; }
        public string Name { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public bool HasDisability { get; set; }
        public string? CVFilePath { get; set; }
        public string? DocumentFilePath { get; set; }
        public ApplicationStatu ApplicationStatus { get; set; }

        public DateTime DateOfBirth { get; set; }
        public List<Certificate>? Certificates { get; set; }
        public List<EmploymentOffer>? EmploymentOffers { get; set; }

        public string? SignedContractPath { get; set; }

    }

    public enum ApplicationStatu
    {
        Pending,
        Approved,
        Declined
    }
}
