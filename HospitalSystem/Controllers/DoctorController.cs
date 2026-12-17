using HospitalSystem.DataAccess;
using HospitalSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Doctor?doctorName=..&specialization=..&page=1
        public IActionResult Index(string? doctorName, string? specialization, int page = 1)
        {
            var doctors = _context.Doctors.AsNoTracking().AsQueryable();

            // ===== Filter =====
            if (!string.IsNullOrWhiteSpace(doctorName))
            {
                var name = doctorName.Trim();
                doctors = doctors.Where(d => d.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(specialization))
            {
                doctors = doctors.Where(d => d.Specialization == specialization);
            }

            // ===== Pagination =====
            int totalCount = doctors.Count();
            int totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (totalPages == 0) totalPages = 1;
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var result = doctors
                .OrderBy(d => d.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var vm = new DoctorFilterVM
            {
                DoctorName = doctorName,
                Specialization = specialization,
                Page = page,
                TotalPages = totalPages,
                Doctors = result,
                Specializations = _context.Doctors
                    .Select(d => d.Specialization)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList()
            };

            return View(vm);
        }
    }
}
