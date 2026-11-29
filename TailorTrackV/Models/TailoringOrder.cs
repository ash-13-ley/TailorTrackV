using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static TailorTrackV.Models.Enums;

namespace TailorTrackV.Models
{
    public class TailoringOrder
    {
        public int Id { get; set; }

        // Foreign Key
        [Required]
        public int ClientProfileId { get; set; }

        // Navigation Property
        public ClientProfile? ClientProfile { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Clothing Type")]
        public string ClothingType { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Display(Name = "Order Status")]
        public OrderStatus Status { get; set; }
            = OrderStatus.MeasurementTaken;

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Date Created")]
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;
    }
}
