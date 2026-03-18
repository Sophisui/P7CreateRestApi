using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTO
{
    public class UpdateBidListDTO
    {
        [Required(ErrorMessage = "Account is required")]
        [StringLength(100, ErrorMessage = "Account cannot exceed 100 characters")]
        public string Account { get; set; } = string.Empty;

        [Required(ErrorMessage = "BidType is required")]
        [StringLength(100, ErrorMessage = "BidType cannot exceed 100 characters")]
        public string BidType { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "BidQuantity must be positive")]
        public double? BidQuantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "AskQuantity must be positive")]
        public double? AskQuantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Bid must be positive")]
        public double? Bid { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Ask must be positive")]
        public double? Ask { get; set; }

        public string Benchmark { get; set; } = string.Empty;
        public DateTime? BidListDate { get; set; }
        public string Commentary { get; set; } = string.Empty;
        public DateTime? RevisionDate { get; set; }
    }
}