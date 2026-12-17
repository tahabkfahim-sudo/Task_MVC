using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string PatientName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        // FK => Doctor
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;
    }
}
