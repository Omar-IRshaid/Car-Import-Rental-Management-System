using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class Context : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<RentalAgent> RentalAgents { get; set; }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Car> Cars { get; set; }

        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ExtraFee> ExtraFees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=FinalDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure RentalAgentStatus enum conversion
            modelBuilder.Entity<RentalAgent>()
                .Property(ra => ra.Status)
                .HasConversion<string>();

            // Configure CarStatus enum conversion
            modelBuilder.Entity<Car>()
                .Property(c => c.Status)
                .HasConversion<string>();
        }
    }
}
