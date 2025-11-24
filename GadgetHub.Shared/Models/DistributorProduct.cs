using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class DistributorProduct
    {
        public int Id { get; set; }
        
        public int DistributorId { get; set; }
        
        public int ProductId { get; set; }
        
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }
        
        public int MinOrderQuantity { get; set; } = 1;
        
        public int EstimatedDeliveryDays { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Distributor Distributor { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}