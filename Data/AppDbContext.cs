using BloodManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BloodManagementSystem.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Donor> Donors { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<BloodRequest> BloodRequests { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<BloodStock> BloodStocks { get; set; }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);
            b.Entity<BloodStock>().HasData(
                new BloodStock { Id = 1, BloodGroup = "A+", Units = 10 },
                new BloodStock { Id = 2, BloodGroup = "A-", Units = 5 },
                new BloodStock { Id = 3, BloodGroup = "B+", Units = 15 },
                new BloodStock { Id = 4, BloodGroup = "B-", Units = 3 },
                new BloodStock { Id = 5, BloodGroup = "AB+", Units = 8 },
                new BloodStock { Id = 6, BloodGroup = "AB-", Units = 2 },
                new BloodStock { Id = 7, BloodGroup = "O+", Units = 20 },
                new BloodStock { Id = 8, BloodGroup = "O-", Units = 7 }
            );
        }
    }
}