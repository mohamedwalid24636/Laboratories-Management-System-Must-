
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        public DbSet<Appiontment> Appiontments { get; set; }
        public DbSet<Appointment_TimeSlote_Table> Applications { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Device_Hardware_Table> Devices_Hardware { get; set; }
        public DbSet<Device_Software_Table> Devices_software { get; set; }
        public DbSet<Hardware> Hardwares { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Lab> Labs { get; set; }
        public DbSet<Lab_Facility_Table> Labs_Facilities { get; set; }
        public DbSet<MintorReport> MintorReports { get; set; }
        public DbSet<Software> Softwares { get; set; }
        public DbSet<StudentIssue> StudentIssues { get; set; }
        public DbSet<TimeSlot> Timeslots { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Request> Requests { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Device_Hardware_Table>()
                .HasKey(x => new { x.DeviceId, x.HardwareId });

            modelBuilder.Entity<Device_Hardware_Table>()
                .HasOne(x => x.Device)
                .WithMany(x => x.Device_Hardwares)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Device_Hardware_Table>()
                .HasOne(x => x.Hardware)
                .WithMany(x => x.Device_Hardwares)
                .HasForeignKey(x => x.HardwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Device_Software_Table>()
                .HasKey(x => new { x.DeviceId, x.SoftwareId });

            modelBuilder.Entity<Device_Software_Table>()
                .HasOne(x => x.Device)
                .WithMany(x => x.Device_Softwares)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Device_Software_Table>()
                .HasOne(x => x.Software)
                .WithMany(x => x.Device_Softwares)
                .HasForeignKey(x => x.SoftwareId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment_TimeSlote_Table>()
                .HasKey(x => new { x.AppointmentId, x.TimeSloteId });

            modelBuilder.Entity<Appointment_TimeSlote_Table>()
                .HasOne(x => x.Appointment)
                .WithMany(x => x.appointment_TimeSlote_Table)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment_TimeSlote_Table>()
                .HasOne(x => x.TimeSlote)
                .WithMany(x => x.Appointment_TimeSlotes)
                .HasForeignKey(x => x.TimeSloteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lab_Facility_Table>()
                .HasKey(x => new { x.LabId, x.FacilityId });

            modelBuilder.Entity<Lab_Facility_Table>()
                .HasOne(x => x.Lab)
                .WithMany(x => x.Lab_Facilities)
                .HasForeignKey(x => x.LabId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lab_Facility_Table>()
                .HasOne(x => x.Facility)
                .WithMany(x => x.Lab_Facilities)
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
        }
    }
}
