
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        public DbSet<Building> Buildings { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<LabHardware> Labs_Hardware { get; set; }
        public DbSet<LabEquipment> Labs_Equipment { get; set; }
        public DbSet<LabSoftware> Labs_Software { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Hardware> Hardwares { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Lab> Labs { get; set; }
        public DbSet<LabFacility> Labs_Facilities { get; set; }
        public DbSet<Software> Softwares { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LabHardware>()
                .HasKey(x => new { x.LabId, x.HardwareId });

            modelBuilder.Entity<LabHardware>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.LabHardwares)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LabHardware>()
                .HasOne(x => x.Hardware)
                .WithMany(x => x.LabHardwares)
                .HasForeignKey(x => x.HardwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LabSoftware>()
                .HasKey(x => new { x.LabId, x.SoftwareId });

            modelBuilder.Entity<LabSoftware>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.LabSoftwares)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LabSoftware>()
                .HasOne(x => x.Software)
                .WithMany(x => x.LabSoftwares)
                .HasForeignKey(x => x.SoftwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LabEquipment>()
                .HasKey(x => new { x.LabId, x.EquipmentId });

            modelBuilder.Entity<LabEquipment>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.LabEquipments)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LabEquipment>()
                .HasOne(x => x.Equipment)
                .WithMany(x => x.LabEquipments)
                .HasForeignKey(x => x.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LabFacility>()
                .HasKey(x => new { x.LabId, x.FacilityId });

            modelBuilder.Entity<LabFacility>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.LabFacilities)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LabFacility>()
                .HasOne(x => x.Facility)
                .WithMany(x => x.LabFacilities)
                .HasForeignKey(x => x.FacilityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lab>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Labs)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Device>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.Devices)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Request>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.Requests)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
