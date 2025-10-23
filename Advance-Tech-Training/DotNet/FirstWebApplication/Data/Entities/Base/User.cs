using System.ComponentModel.DataAnnotations;

namespace FirstWebApplication.Data.Entities.Base
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required] 
        public  int Age { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public DateTime? DateOfBirth { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public DateTime StartTime { get; set; }

        public ICollection<Appointment>? Appointment { get; set; }
    }
}
