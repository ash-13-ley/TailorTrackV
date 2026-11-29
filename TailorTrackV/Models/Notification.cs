using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TailorTrackV.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        [Display(Name = "Date Created")]
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;
    }
}
