using BloodManagementSystem.Data;
using BloodManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodManagementSystem.Services
{
    public class DonorService
    {
        private readonly AppDbContext _db;
        public DonorService(AppDbContext db) { _db = db; }

        public async Task<List<Donor>> GetAllAsync() =>
            await _db.Donors.Where(d => !d.IsDeleted).ToListAsync();

        public async Task<Donor?> GetByIdAsync(int id) =>
            await _db.Donors.FindAsync(id);

        public async Task<List<Donor>> SearchAsync(string bg) =>
            await _db.Donors.Where(d => d.BloodGroup == bg && !d.IsDeleted).ToListAsync();

        public async Task<bool> AddAsync(Donor d)
        {
            if (d.Age < 18 || d.Age > 65) return false;
            _db.Donors.Add(d);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task UpdateAsync(Donor d)
        {
            _db.Donors.Update(d);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var d = await GetByIdAsync(id);
            if (d != null) { d.IsDeleted = true; await _db.SaveChangesAsync(); }
        }
    }

    public class HospitalService
    {
        private readonly AppDbContext _db;
        public HospitalService(AppDbContext db) { _db = db; }

        public async Task<List<Hospital>> GetAllAsync() =>
            await _db.Hospitals.Where(h => !h.IsDeleted).ToListAsync();

        public async Task<Hospital?> GetByIdAsync(int id) =>
            await _db.Hospitals.FindAsync(id);

        public async Task AddAsync(Hospital h)
        {
            _db.Hospitals.Add(h);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Hospital h)
        {
            _db.Hospitals.Update(h);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var h = await GetByIdAsync(id);
            if (h != null) { h.IsDeleted = true; await _db.SaveChangesAsync(); }
        }
    }

    public class BloodRequestService
    {
        private readonly AppDbContext _db;
        public BloodRequestService(AppDbContext db) { _db = db; }

        public async Task<List<BloodRequest>> GetAllAsync() =>
            await _db.BloodRequests
                .Include(r => r.Hospital)
                .Where(r => !r.IsDeleted)
                .ToListAsync();

        public async Task AddAsync(BloodRequest r)
        {
            _db.BloodRequests.Add(r);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ApproveAsync(int id)
        {
            var r = await _db.BloodRequests.FindAsync(id);
            if (r == null) return false;
            var stock = await _db.BloodStocks
                .FirstOrDefaultAsync(s => s.BloodGroup == r.BloodGroup);
            if (stock == null || stock.Units < r.UnitsNeeded) return false;
            stock.Units -= r.UnitsNeeded;
            r.Status = RequestStatus.Approved;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task RejectAsync(int id)
        {
            var r = await _db.BloodRequests.FindAsync(id);
            if (r == null) return;
            r.Status = RequestStatus.Rejected;
            await _db.SaveChangesAsync();
        }
    }

    public class DonationService
    {
        private readonly AppDbContext _db;
        public DonationService(AppDbContext db) { _db = db; }

        public async Task<List<Donation>> GetAllAsync() =>
            await _db.Donations.Include(d => d.Donor).ToListAsync();

        public async Task<bool> AddAsync(int donorId, string bg, int units)
        {
            var donor = await _db.Donors.FindAsync(donorId);
            if (donor == null || !donor.IsEligible) return false;
            _db.Donations.Add(new Donation
            {
                DonorId = donorId,
                BloodGroup = bg,
                Units = units,
                DonationDate = DateTime.Now
            });
            var stock = await _db.BloodStocks
                .FirstOrDefaultAsync(s => s.BloodGroup == bg);
            if (stock != null) stock.Units += units;
            await _db.SaveChangesAsync();
            return true;
        }
    }

    public class DashboardStats
    {
        public int TotalDonors { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int TotalHospitals { get; set; }
        public int TotalDonations { get; set; }
        public List<BloodStock> Stock { get; set; } = new();
    }

    public class DashboardService
    {
        private readonly AppDbContext _db;
        public DashboardService(AppDbContext db) { _db = db; }

        public async Task<DashboardStats> GetStatsAsync()
        {
            return new DashboardStats
            {
                TotalDonors = await _db.Donors.CountAsync(d => !d.IsDeleted),
                TotalRequests = await _db.BloodRequests.CountAsync(r => !r.IsDeleted),
                PendingRequests = await _db.BloodRequests.CountAsync(r => r.Status == RequestStatus.Pending),
                TotalHospitals = await _db.Hospitals.CountAsync(h => !h.IsDeleted),
                TotalDonations = await _db.Donations.CountAsync(),
                Stock = await _db.BloodStocks.ToListAsync()
            };
        }
    }
}