using Microsoft.EntityFrameworkCore;
using SIM.Models;
using SIM.Models.DTOs;

namespace SIM.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Shoes> Shoes { get; set; }
        public DbSet<Variants> ShoeVariants { get; set; }
        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShoeWithVariantsDTO>().HasNoKey();
            modelBuilder.Entity<ReadVariantDTO>().HasNoKey();
            modelBuilder.Entity<ReadUserDTO>().HasNoKey();
        }
    }
}
