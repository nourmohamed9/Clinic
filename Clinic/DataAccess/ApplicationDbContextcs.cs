using Clinic.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinic.DataAccess
{
    public class ApplicationDbContextcs:DbContext
    {
        public DbSet<Patientcs> patientcs { get; set; }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<DoctorPatient> doctorPatients { get; set; }
        public DbSet<Appointment> Appointment { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-EMOIHI8\\SQLEXPRESS;database=Clinic;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DoctorPatient>()
                .HasKey(e=>new { e.PatientId,  e.DoctorId });
            modelBuilder.Entity<Appointment>()
                .HasKey(e => new { e.DoctorId, e.PatientName });
        }
    }
}
