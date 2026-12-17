using HospitalSystem.Models;

namespace HospitalSystem.ViewModels
{
    public class DoctorFilterVM
    {
        // Filter values
        public string? DoctorName { get; set; }
        public string? Specialization { get; set; }

        // Pagination
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }

        // Data
        public List<Doctor> Doctors { get; set; } = new();
        public List<string> Specializations { get; set; } = new();
    }
}
