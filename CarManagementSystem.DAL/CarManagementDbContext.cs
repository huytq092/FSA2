using CarManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagementSystem.DAL
{
    public class CarManagementDbContext : DbContext
    {
        private readonly string _connectionString;

        public CarManagementDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbSet<CarInfo> Cars { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<Fuel> Fuels { get; set; }
        public DbSet<Engine> Engines { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CarInfo>().ToTable("CarInfo").HasKey(c => c.CarID);
            modelBuilder.Entity<Color>().ToTable("Color").HasKey(c => c.ColorID);
            modelBuilder.Entity<Fuel>().ToTable("Fuel").HasKey(f => f.FuelID);
            modelBuilder.Entity<Engine>().ToTable("Engine").HasKey(e => e.EngineID);

            modelBuilder.Entity<CarInfo>()
                .HasOne(c => c.Color)
                .WithMany()
                .HasForeignKey(c => c.ColorID);

            modelBuilder.Entity<CarInfo>()
                .HasOne(c => c.Fuel)
                .WithMany()
                .HasForeignKey(c => c.FuelID);

            modelBuilder.Entity<CarInfo>()
                .HasOne(c => c.Engine)
                .WithMany()
                .HasForeignKey(c => c.EngineID);
        }
    }
}
