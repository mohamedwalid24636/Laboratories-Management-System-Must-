
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentTimeSlot> Applications { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceHardware> Devices_Hardware { get; set; }
        public DbSet<DeviceSoftware> Devices_software { get; set; }
        public DbSet<Hardware> Hardwares { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Lab> Labs { get; set; }
        public DbSet<LabFacility> Labs_Facilities { get; set; }
        public DbSet<Software> Softwares { get; set; }
        public DbSet<TimeSlot> Timeslots { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DeviceHardware>()
                .HasKey(x => new { x.DeviceId, x.HardwareId });

            modelBuilder.Entity<DeviceHardware>()
                .HasOne(x => x.Device)
                .WithMany(x => x.DeviceHardwares)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeviceHardware>()
                .HasOne(x => x.Hardware)
                .WithMany(x => x.DeviceHardwares)
                .HasForeignKey(x => x.HardwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeviceSoftware>()
                .HasKey(x => new { x.DeviceId, x.SoftwareId });

            modelBuilder.Entity<DeviceSoftware>()
                .HasOne(x => x.Device)
                .WithMany(x => x.DeviceSoftwares)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeviceSoftware>()
                .HasOne(x => x.Software)
                .WithMany(x => x.DeviceSoftwares)
                .HasForeignKey(x => x.SoftwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppointmentTimeSlot>()
                .HasKey(x => new { x.AppointmentId, x.TimeSlotId });

            modelBuilder.Entity<AppointmentTimeSlot>()
                .HasOne(x => x.Appointment)
                .WithMany(x => x.AppointmentTimeSlots)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppointmentTimeSlot>()
                .HasOne(x => x.TimeSlot)
                .WithMany(x => x.AppointmentTimeSlots)
                .HasForeignKey(x => x.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LabFacility>()
                .HasKey(x => new { x.LabId, x.FacilityId });

            modelBuilder.Entity<LabFacility>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.LabFacilities)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Restrict);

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
