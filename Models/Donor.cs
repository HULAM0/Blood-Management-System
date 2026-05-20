namespace BloodManagementSystem.Models
{
    // Donor inherits BaseEntity (OOP: Inheritance)
    public class Donor : BaseEntity
    {
        public string FullName { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string City { get; set; } = "";
        public bool IsEligible { get; set; } = true;
        // One donor has many donations (OOP: Composition)
        public List<Donation> Donations { get; set; } = new();
    }

    // Donation belongs to a donor
    public class Donation : BaseEntity
    {
        public int DonorId { get; set; }
        public Donor? Donor { get; set; }
        public string BloodGroup { get; set; } = "";
        public int Units { get; set; } = 1;
        public DateTime DonationDate { get; set; } = DateTime.Now;
    }
}