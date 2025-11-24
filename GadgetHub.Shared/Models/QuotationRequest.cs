using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Shared.Models
{
    public class QuotationRequest
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        
        public int DistributorId { get; set; }
        
        public QuotationStatus Status { get; set; } = QuotationStatus.Pending;
        
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ResponseDate { get; set; }
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Order Order { get; set; } = null!;
        public virtual Distributor Distributor { get; set; } = null!;
    }
} 