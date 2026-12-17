using HospitalSystem.DataAccess;
using HospitalSystem.Models;
using HospitalSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Appointment  => All booked appointments
        public IActionResult Index()
        {
            var appointments = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToList();

            return View(appointments);
        }

        // GET: /Appointment/Create?doctorId=4
        public IActionResult Create(int doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor is null)
                return NotFound();

            var vm = new BookAppointmentVM
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                Specialization = doctor.Specialization,
                DoctorImg = doctor.Img,
                TimeSlots = GetTimeSlots()
            };

            return View(vm);
        }

        // POST: /Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookAppointmentVM vm)
        {
            var doctor = _context.Doctors.Find(vm.DoctorId);
            if (doctor is null)
                return NotFound();

            // ===== Date Restriction: Sunday -> Thursday only =====
            if (vm.AppointmentDate.HasValue)
            {
                var date = vm.AppointmentDate.Value.Date;

                if (date < DateTime.Today)
                    ModelState.AddModelError(nameof(vm.AppointmentDate), "You can't book a date in the past.");

                if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                    ModelState.AddModelError(nameof(vm.AppointmentDate), "Appointments are available from Sunday to Thursday only.");
            }

            // ===== Time Slots: 9:00 AM -> 4:30 PM every 30 minutes =====
            if (vm.AppointmentTime.HasValue && !GetTimeSlots().Contains(vm.AppointmentTime.Value))
            {
                ModelState.AddModelError(nameof(vm.AppointmentTime), "Please choose one of the available time slots.");
            }

            // ===== Prevent Double Booking =====
            if (vm.AppointmentDate.HasValue && vm.AppointmentTime.HasValue)
            {
                var date = vm.AppointmentDate.Value.Date;
                var time = vm.AppointmentTime.Value;

                bool isBooked = _context.Appointments.Any(a =>
                    a.DoctorId == vm.DoctorId &&
                    a.AppointmentDate == date &&
                    a.AppointmentTime == time);

                if (isBooked)
                    ModelState.AddModelError(string.Empty,
                        $"{doctor.Name} already has an appointment on {date:dd/MM/yyyy} at {DateTime.Today.Add(time):h:mm tt}. Please choose another time.");
            }

            if (!ModelState.IsValid)
            {
                // refill display data and return the same form
                vm.DoctorName = doctor.Name;
                vm.Specialization = doctor.Specialization;
                vm.DoctorImg = doctor.Img;
                vm.TimeSlots = GetTimeSlots();
                return View(vm);
            }

            var appointment = new Appointment
            {
                PatientName = vm.PatientName.Trim(),
                AppointmentDate = vm.AppointmentDate!.Value.Date,
                AppointmentTime = vm.AppointmentTime!.Value,
                DoctorId = vm.DoctorId
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Success"] = $"Appointment booked successfully with {doctor.Name}.";
            return RedirectToAction(nameof(Index));
        }

        // 9:00, 9:30, 10:00 ... 4:30 PM
        private static List<TimeSpan> GetTimeSlots()
        {
            var slots = new List<TimeSpan>();
            var start = new TimeSpan(9, 0, 0);
            var end = new TimeSpan(16, 30, 0);

            for (var t = start; t <= end; t = t.Add(TimeSpan.FromMinutes(30)))
                slots.Add(t);

            return slots;
        }
    }
}
