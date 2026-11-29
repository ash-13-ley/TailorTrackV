using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TailorTrackV.Models
{
    public class MeasurementCard
    {
        public int Id { get; set; }

        // Foreign Key
        [Required]
        public int ClientProfileId { get; set; }

        // Navigation Property
        public ClientProfile? ClientProfile { get; set; }

        // Measurements
        [Range(0, 100)]
        public decimal Chest { get; set; }

        [Range(0, 100)]
        public decimal Waist { get; set; }

        [Range(0, 100)]
        public decimal Hips { get; set; }

        [Range(0, 100)]
        public decimal Shoulder { get; set; }

        [Range(0, 100)]
        public decimal Sleeve { get; set; }

        [Range(0, 100)]
        public decimal Neck { get; set; }

        [Range(0, 100)]
        public decimal Inseam { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [Display(Name = "Date Recorded")]
        public DateTime DateRecorded { get; set; } = DateTime.Now;

        public string ClothingType { get; set; }
    }
}
