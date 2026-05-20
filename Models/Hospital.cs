namespace BloodManagementSystem.Models
{
    // Hospital inherits BaseEntity (OOP: Inheritance)
    public class Hospital : BaseEntity
    {
        public string Name { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public bool IsApproved { get; set; } = false;
        // One hospital has many requests (OOP: Composition)
        public List<BloodRequest> BloodRequests { get; set; } = new();
    }

    // Status options for blood request
    public enum RequestStatus { Pending, Approved, Rejected }

    // Blood request belongs to a hospital
    public class BloodRequest : BaseEntity
    {
        public string PatientName { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public int UnitsNeeded { get; set; }
        public string Reason { get; set; } = "";
        public DateTime RequiredDate { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }
    }
}