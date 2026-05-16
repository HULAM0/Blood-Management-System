// BaseEntity.cs
// This is the base class for all models (Encapsulation + Inheritance OOP concepts)
namespace BloodManagementSystem.Models.Base
{
    public abstract class BaseEntity
    {
        // Every table will have these common fields
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false; // Soft delete
    }
}