using GadgetHub.Shared.DTOs;

namespace GadgetHub.Customer.Models
{
    public class HomeViewModel
    {
        public List<ProductDto> FeaturedProducts { get; set; } = new List<ProductDto>();
        public List<string> Categories { get; set; } = new List<string>();
        public List<string> Brands { get; set; } = new List<string>();
        public int TotalProducts { get; set; }
    }
} 