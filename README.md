# Hospital Appointment System – ASP.NET Core MVC (.NET 11)

## تشغيل المشروع
1. افتح `HospitalSystem.sln` في Visual Studio 2026 (لازم يكون عندك .NET 11 SDK).
2. لو بتستخدم SQL Server عادي مش LocalDB، غيّر الـ Connection String في `appsettings.json` مثلاً:
   `Server=.;Database=HospitalSystemDb;Trusted_Connection=True;TrustServerCertificate=True`
3. من **Tools → NuGet Package Manager → Package Manager Console** اكتب:
   ```
   Add-Migration Initial
   Update-Database
   ```
   (ده هيعمل الداتا بيز والجداول ويدخل الـ Mock Data: 12 دكتور + 3 مواعيد).
4. شغّل المشروع (F5).

## هيكل المشروع
```
HospitalSystem/
├─ Controllers/     HomeController, DoctorController, AppointmentController
├─ DataAccess/      ApplicationDbContext (Mapping + Mock Data)
├─ Models/          Doctor, Appointment
├─ ViewModels/      DoctorFilterVM, BookAppointmentVM, ErrorViewModel
├─ Views/           Home, Doctor, Appointment, Shared (_Layout)
└─ wwwroot/         css, images, lib (bootstrap, jquery, validation)
```

## ERD
```
Doctor (1) ────< (Many) Appointment
Doctor:      Id, Name, Specialization, Img
Appointment: Id, PatientName, AppointmentDate, AppointmentTime, DoctorId (FK)
Unique Index: (DoctorId, AppointmentDate, AppointmentTime)  -> منع الحجز المكرر
```

## المتطلبات اللي اتعملت
- Home Page: زرار Make Appointment و View Appointments
- Doctors Page: كل الدكاترة + فلتر بالاسم والتخصص + Pagination (6 في الصفحة)
- Book Appointment: فورم (Patient Name, Date, Time) → يتحفظ في جدول Appointments → Redirect لصفحة المواعيد
- Appointments Page: Patient, Doctor, Specialization, Date, Time
- Optional: الأيام من الأحد للخميس بس، Time Slots كل 30 دقيقة من 9:00 لـ 4:30، منع الحجز المكرر، Bootstrap UI
