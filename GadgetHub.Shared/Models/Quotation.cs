using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public enum QuotationStatus
    {
        Requested = 0,
        Pending = 1,
        Submitted = 2,
        Accepted = 3,
        Rejected = 4,
        Expired = 5
    }

    public class Quotation
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string QuotationNumber { get; set; } = string.Empty;
        
        public int OrderId { get; set; }
        
        public int DistributorId { get; set; }
        
        public QuotationStatus Status { get; set; } = QuotationStatus.Requested;
        
        public decimal TotalAmount { get; set; }
        
        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? SubmittedDate { get; set; }
        
        public DateTime? ExpiryDate { get; set; }
        
        public int EstimatedDeliveryDays { get; set; }
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Order Order { get; set; } = null!;
        public virtual Distributor Distributor { get; set; } = null!;
        public virtual ICollection<QuotationItem> QuotationItems { get; set; } = new List<QuotationItem>();
    }
}