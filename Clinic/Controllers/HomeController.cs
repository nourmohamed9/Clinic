using Clinic.DataAccess;
using Clinic.Models;
using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Clinic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        ApplicationDbContextcs _context = new ApplicationDbContextcs();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult Book_an_approintment(string Doctorname,string specialized, int id,int page=1)
        {
           // var doctors = new List<SampleDataDoctor>();
           
            var data = new SampleDataDoctor();  // 
            var doctors = data.doctors.AsQueryable();          //

       
            if(Doctorname is not null)
            {
                doctors = doctors.Where(e => e.Name.Contains(Doctorname)).AsQueryable();
                ViewBag.Doctorname = Doctorname;
            }
            if (specialized is not null)
            {
                doctors = doctors.Where(e => e.Specialization.Contains(specialized)).AsQueryable();
                ViewBag.specialized = specialized;

            }
            ViewBag.totalpages =Math.Ceiling( doctors.Count() / 1.1);
            ViewBag.currentpage = page;
          doctors=  doctors.Skip((page-1)*2).Take(2);
          var doctor=  _context.doctors.AsNoTracking().AsQueryable();
            //ViewData["doctors"]=doctor.AsNoTracking().ToList();
            var i = _context.doctors.Where(e => e.Id == id).FirstOrDefault();
            return View(doctors.AsEnumerable());



        }
        public IActionResult CompleteAppointment(int id)//
        {
            var data = new SampleDataDoctor();
            var doctor = data.doctors.FirstOrDefault(d => d.Id == id);
            //
           /* if (AppointmentDate is not null)
            {
                ViewBag.AppointmentDate = AppointmentDate;
            }

            if (AppointmentTime is not null)
            {
                ViewBag.AppointmentTime = AppointmentTime;
            }
            if (AppointmentDate is null || AppointmentTime is null)
            {
                ViewBag.Message = "enter your Appointment";
                return View(doctor);
            }
            // 
            bool isBooked = AppointmentDatacs.Appointments.Any(a =>
                a.DoctorId == id &&
                a.AppointmentDate.Date == AppointmentDate.Value.Date &&
                a.AppointmentTime == AppointmentTime.Value
            );

            if (!isBooked)
            {
                ViewBag.Message = " is booked ";
            }
            else
            {
                // 
               /* AppointmentDatacs.Appointments.Add(new Appointment
                {
                    DoctorId = id,
                    PatientName = PatientName,
                    AppointmentDate = AppointmentDate.Value,
                    AppointmentTime = AppointmentTime.Value
                });

                ViewBag.Message = "saved ";*/
           /* }*/
         /*   Appointment appointment = new Appointment() { DoctorId = DoctorId, PatientName = PatientName, AppointmentDate = AppointmentDate.Value, AppointmentTime = AppointmentTime.Value };
            _context.Appointment.Add(appointment);
            _context.SaveChanges();*/
            

            // return View(doctor);
            return View(doctor);
        }

        [HttpPost]
        public IActionResult CompleteAppointment( int Id,string? patientName,DateOnly ? AppointmentDate, TimeOnly? AppointmentTime)
               
        {
            var doctor = _context.doctors.FirstOrDefault(d => d.Id == Id);

            Appointment appointment = new Appointment() { DoctorId = Id, PatientName = patientName, AppointmentDate = AppointmentDate.Value, AppointmentTime = AppointmentTime.Value };
            _context.Appointment.Add(appointment);
            _context.SaveChanges();


            return RedirectToAction("Index", "Appointment");
            //return View(doctor);
        }
        /*public IActionResult Appointment()//
        {
            return RedirectToAction("Index", "Appointment");
        }*/


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
