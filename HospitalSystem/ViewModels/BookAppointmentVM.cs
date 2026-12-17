using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.ViewModels
{
    public class BookAppointmentVM
    {
        public int DoctorId { get; set; }

        // For display only
        public string? DoctorName { get; set; }
        public string? Specialization { get; set; }
        public string? DoctorImg { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a date")]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Please choose a time")]
        [Display(Name = "Time")]
        public TimeSpan? AppointmentTime { get; set; }

        // Available slots for the dropdown
        public List<TimeSpan> TimeSlots { get; set; } = new();
    }
}
