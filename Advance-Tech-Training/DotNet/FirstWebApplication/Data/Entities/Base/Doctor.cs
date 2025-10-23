using System.ComponentModel.DataAnnotations;

namespace FirstWebApplication.Data.Entities.Base
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }
        [Required]
        public string DoctorName { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Specialty { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
