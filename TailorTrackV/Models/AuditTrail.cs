using System.ComponentModel.DataAnnotations;

namespace TailorTrackV.Models
{
    public class AuditTrail
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }
            = string.Empty;

        [Required]
        [StringLength(300)]
        public string Action { get; set; }
            = string.Empty;

        [StringLength(100)]
        public string? EntityName { get; set; }

        public int? EntityId { get; set; }

        [Display(Name = "Timestamp")]
        public DateTime Timestamp { get; set; }
            = DateTime.Now;
    }
}
