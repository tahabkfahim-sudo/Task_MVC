using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Mapping =====
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.AppointmentDate)
                .HasColumnType("date");

            // Prevent Double Booking on the database level too
            // (same doctor + same date + same time = not allowed)
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.AppointmentTime })
                .IsUnique();

            // ===== Mock Data =====
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1,  Name = "Dr Ahmed Hassan",   Specialization = "Cardiology",  Img = "doctor1.jpg" },
                new Doctor { Id = 2,  Name = "Dr Mohamed Khaled", Specialization = "Dermatology", Img = "doctor2.jpg" },
                new Doctor { Id = 3,  Name = "Dr Ali Mohamed",    Specialization = "Dentistry",   Img = "doctor3.jpg" },
                new Doctor { Id = 4,  Name = "Dr Samir Ebrahim",  Specialization = "Pediatrics",  Img = "doctor4.jpg" },
                new Doctor { Id = 5,  Name = "Dr Karim Adel",     Specialization = "Neurology",   Img = "doctor5.jpg" },
                new Doctor { Id = 6,  Name = "Dr Nour Hassan",    Specialization = "Orthopedics", Img = "doctor6.jpg" },
                new Doctor { Id = 7,  Name = "Dr Omar Farouk",    Specialization = "Cardiology",  Img = "doctor3.jpg" },
                new Doctor { Id = 8,  Name = "Dr Youssef Mostafa",Specialization = "Pediatrics",  Img = "doctor5.jpg" },
                new Doctor { Id = 9,  Name = "Dr Hany Saeed",     Specialization = "Neurology",   Img = "doctor6.jpg" },
                new Doctor { Id = 10, Name = "Dr Tarek Nabil",    Specialization = "Dermatology", Img = "doctor1.jpg" },
                new Doctor { Id = 11, Name = "Dr Mahmoud Fathy",  Specialization = "Orthopedics", Img = "doctor4.jpg" },
                new Doctor { Id = 12, Name = "Dr Amr Ashraf",     Specialization = "Dentistry",   Img = "doctor2.jpg" }
            );

            modelBuilder.Entity<Appointment>().HasData(
                new Appointment { Id = 1, PatientName = "Patient 1", DoctorId = 1, AppointmentDate = new DateTime(2026, 3, 15), AppointmentTime = new TimeSpan(10, 0, 0) },
                new Appointment { Id = 2, PatientName = "Patient 2", DoctorId = 4, AppointmentDate = new DateTime(2026, 3, 16), AppointmentTime = new TimeSpan(9, 30, 0) },
                new Appointment { Id = 3, PatientName = "Patient 3", DoctorId = 6, AppointmentDate = new DateTime(2026, 3, 17), AppointmentTime = new TimeSpan(14, 0, 0) }
            );
        }
    }
}
