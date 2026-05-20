namespace BloodManagementSystem.Models
{
    // Tracks blood units for each blood group
    public class BloodStock
    {
        public int Id { get; set; }
        public string BloodGroup { get; set; } = "";
        public int Units { get; set; } = 0;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}