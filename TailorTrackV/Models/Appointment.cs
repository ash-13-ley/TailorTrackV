using System.ComponentModel.DataAnnotations;
using static TailorTrackV.Models.Enums;

namespace TailorTrackV.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int ClientProfileId { get; set; }

        public ClientProfile? ClientProfile { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string ServiceType { get; set; }

        public string Notes { get; set; }

        public AppointmentStatus Status { get; set; }
        = AppointmentStatus.Pending;

        public string? CancellationReason { get; set; }

        public string? CancelledBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
