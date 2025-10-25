using ContactDoctor.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        public int Age { get; set; }

        [Required]
        public string Phone { get; set; }= string.Empty;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [ValidateNever]
        public Doctor Doctor { get; set; }
    }
}
