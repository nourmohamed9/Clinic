using Clinic.DataAccess;
using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Controllers
{

    public class AppointmentController : Controller
    {
        ApplicationDbContextcs _context = new ApplicationDbContextcs();

        public IActionResult Index()
        {
            var i = _context.Appointment.Include(e => e.doctor).Include(e => e.Patientcs).ToList();
            return View(i);
        }
       
    }
}
