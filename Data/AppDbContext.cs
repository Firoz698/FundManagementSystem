using Microsoft.EntityFrameworkCore;
using FundManagementSystem.Models;

namespace FundManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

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
                new User { Id = 1, Name = "Ahmed Rahman", Phone = "01711-000001", Address = "Dhaka, Bangladesh", JoinDate = new DateTime(2024, 1, 1) },
                new User { Id = 2, Name = "Karim Hossain", Phone = "01711-000002", Address = "Chittagong, Bangladesh", JoinDate = new DateTime(2024, 1, 15) },
                new User { Id = 3, Name = "Rahim Ali", Phone = "01711-000003", Address = "Sylhet, Bangladesh", JoinDate = new DateTime(2024, 2, 1) }
            );

            modelBuilder.Entity<Fund>().HasData(
                new Fund { Id = 1, UserId = 1, Amount = 5000, PaymentNote = "Monthly contribution", Date = new DateTime(2024, 1, 5) },
                new Fund { Id = 2, UserId = 2, Amount = 3000, PaymentNote = "Quarterly deposit", Date = new DateTime(2024, 1, 20) },
                new Fund { Id = 3, UserId = 3, Amount = 4000, PaymentNote = "Annual contribution", Date = new DateTime(2024, 2, 10) },
                new Fund { Id = 4, UserId = 1, Amount = 5000, PaymentNote = "Monthly contribution", Date = new DateTime(2024, 2, 5) },
                new Fund { Id = 5, UserId = 2, Amount = 3000, PaymentNote = "Monthly deposit", Date = new DateTime(2024, 3, 20) }
            );

            modelBuilder.Entity<Donation>().HasData(
                new Donation { Id = 1, Title = "Medical Aid", Description = "Support for community health", Amount = 2000, Date = new DateTime(2024, 1, 25) },
                new Donation { Id = 2, Title = "Education Fund", Description = "School supplies for children", Amount = 3000, Date = new DateTime(2024, 2, 15) },
                new Donation { Id = 3, Title = "Food Distribution", Description = "Ramadan food packages", Amount = 1500, Date = new DateTime(2024, 3, 10) }
            );
        }
    }
}
