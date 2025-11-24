using System.ComponentModel.DataAnnotations;
using GadgetHub.Shared.Models;

namespace GadgetHub.Shared.DTOs
{
    public class QuotationDto
    {
        public int Id { get; set; }
        public string QuotationNumber { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int DistributorId { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public QuotationStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<QuotationItemDto> QuotationItems { get; set; } = new List<QuotationItemDto>();
    }

    public class CreateQuotationRequestDto
    {
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        [MinLength(1, ErrorMessage = "Must specify at least one distributor")]
        public List<int> DistributorIds { get; set; } = new List<int>();
    }

    public class SubmitQuotationDto
    {
        [Required]
        public int QuotationId { get; set; }
        
        [Range(1, 365, ErrorMessage = "Estimated delivery days must be between 1 and 365")]
        public int EstimatedDeliveryDays { get; set; }
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        [Required]
        [MinLength(1, ErrorMessage = "Quotation must contain at least one item")]
        public List<SubmitQuotationItemDto> QuotationItems { get; set; } = new List<SubmitQuotationItemDto>();
    }

    public class QuotationItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class SubmitQuotationItemDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Available quantity cannot be negative")]
        public int AvailableQuantity { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }
        
        [Range(1, 365, ErrorMessage = "Estimated delivery days must be between 1 and 365")]
        public int EstimatedDeliveryDays { get; set; }
        
        [StringLength(200)]
        public string Notes { get; set; } = string.Empty;
    }

    public class QuotationComparisonDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public List<QuotationDto> Quotations { get; set; } = new List<QuotationDto>();
        public QuotationRecommendationDto? Recommendation { get; set; }
    }

    public class QuotationRecommendationDto
    {
        public int RecommendedQuotationId { get; set; }
        public string RecommendedDistributorName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public List<AlternativeQuotationDto> Alternatives { get; set; } = new List<AlternativeQuotationDto>();
    }

    public class AlternativeQuotationDto
    {
        public int QuotationId { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}