
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        public DbSet<Appiontment> appiontments { get; set; }
        public DbSet<Appointment_TimeSlote_Table> applications { get; set; }
        public DbSet<Building> buildings { get; set; }
        public DbSet<Device>   devices { get; set; }
        public DbSet<Device_Software_Table> devices_software { get; set; }
        public DbSet<Hardware> hardwares { get; set; }
        public DbSet<Image > images { get; set; }
        public DbSet<Lab> labs { get; set; }
        public DbSet<MintorReport> mintorReports { get; set; }
        public DbSet<Software> softwares { get; set; }
        public DbSet<StudentIssue> studentIssues { get; set; }
        public DbSet<TimeSlot> timeslots { get; set; }
        public DbSet<User> Users    { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
