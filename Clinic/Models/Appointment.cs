using System.ComponentModel.DataAnnotations;

namespace Clinic.Models
{
    public class Appointment
    {
        [Key] // 
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor doctor { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public Patientcs Patientcs { get; set; }
        public DateOnly  AppointmentDate { get; set; }
       public TimeOnly AppointmentTime { get; set; }
    }
}
