using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public enum OrderStatus
    {
        Pending = 0,
        PendingQuotation = 1,
        QuotationSent = 2,
        QuotationReceived = 3,
        Placed = 4,
        Confirmed = 5,
        Shipped = 6,
        Delivered = 7,
        Cancelled = 8
    }

    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; } = string.Empty;
        
        public int CustomerId { get; set; }
        
        public int? DistributorId { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        
        public decimal TotalAmount { get; set; }
        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        public DateTime? ActualDeliveryDate { get; set; }
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Computed property for string status
        public string StatusString => Status.ToString();
        
        // Navigation properties
        public virtual Customer Customer { get; set; } = null!;
        public virtual Distributor? Distributor { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
    }
}