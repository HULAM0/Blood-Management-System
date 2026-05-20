using Microsoft.AspNetCore.Identity;

namespace BloodManagementSystem.Models
{
    // Base class — Donor and Hospital inherit from this (OOP: Inheritance)
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }

    // Identity user with extra fields
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = "";
        public string BloodGroup { get; set; } = "";
    }
}