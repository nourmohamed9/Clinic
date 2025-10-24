namespace Clinic.Models
{
    public class DoctorPatient
    {
        public int DoctorId { get; set; }
        public Doctor doctor { get; set; }
        public int PatientId { get; set; }
        public Patientcs patient { get; set; }

    }
}
