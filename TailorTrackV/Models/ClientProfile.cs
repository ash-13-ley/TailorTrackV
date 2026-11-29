using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TailorTrackV.Models
{
    public class ClientProfile
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }

        [Required]
        public string FullName { get; set; }

        public string? Address { get; set; }

        [Phone]
        public string? ContactNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Appointment> Appointments { get; set; }
    = new List<Appointment>();

        public ICollection<MeasurementCard> MeasurementCards { get; set; }
            = new List<MeasurementCard>();

        public ICollection<TailoringOrder> TailoringOrders { get; set; }
            = new List<TailoringOrder>();
    }
}
