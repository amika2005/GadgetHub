using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class QuotationItem
    {
        public int Id { get; set; }
        
        public int QuotationId { get; set; }
        
        public int ProductId { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int RequestedQuantity { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Available quantity cannot be negative")]
        public int AvailableQuantity { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        public decimal TotalPrice { get; set; }
        
        public int EstimatedDeliveryDays { get; set; }
        
        [StringLength(200)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Quotation Quotation { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}