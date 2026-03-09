using Microsoft.EntityFrameworkCore;
using FundManagementSystem.Models;

namespace FundManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Fund> Funds { get; set; }
        public DbSet<Donation> Donations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Fund>()
                .HasOne(f => f.User)
                .WithMany(u => u.Funds)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Ahmed Rahman", Phone = "01711111111", Address = "Dhaka, Bangladesh", JoinDate = new DateTime(2024, 1, 1) },
                new User { Id = 2, Name = "Fatema Begum", Phone = "01822222222", Address = "Chittagong, Bangladesh", JoinDate = new DateTime(2024, 2, 1) },
                new User { Id = 3, Name = "Karim Hossain", Phone = "01933333333", Address = "Sylhet, Bangladesh", JoinDate = new DateTime(2024, 3, 1) }
            );

            modelBuilder.Entity<Fund>().HasData(
                new Fund { Id = 1, UserId = 1, Amount = 5000, PaymentNote = "Monthly contribution", Date = new DateTime(2024, 1, 10) },
                new Fund { Id = 2, UserId = 2, Amount = 3000, PaymentNote = "January deposit", Date = new DateTime(2024, 1, 15) },
                new Fund { Id = 3, UserId = 3, Amount = 4000, PaymentNote = "Q1 deposit", Date = new DateTime(2024, 2, 5) },
                new Fund { Id = 4, UserId = 1, Amount = 5000, PaymentNote = "February contribution", Date = new DateTime(2024, 2, 10) },
                new Fund { Id = 5, UserId = 2, Amount = 3000, PaymentNote = "March deposit", Date = new DateTime(2024, 3, 5) }
            );

            modelBuilder.Entity<Donation>().HasData(
                new Donation { Id = 1, Title = "Flood Relief", Description = "Aid for flood victims in Sylhet", Amount = 8000, Date = new DateTime(2024, 1, 20) },
                new Donation { Id = 2, Title = "School Supplies", Description = "Books and stationery for underprivileged children", Amount = 4000, Date = new DateTime(2024, 2, 15) },
                new Donation { Id = 3, Title = "Medical Aid", Description = "Medicine for community clinic", Amount = 3000, Date = new DateTime(2024, 3, 10) }
            );
        }
    }
}
