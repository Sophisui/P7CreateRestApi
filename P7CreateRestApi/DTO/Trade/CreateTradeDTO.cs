using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTO
{

    public class CreateTradeDTO
    {
        [Required(ErrorMessage = "Account is required")]
        [StringLength(100, ErrorMessage = "Account cannot exceed 100 characters")]
        public string Account { get; set; } = string.Empty;

        [Required(ErrorMessage = "AccountType is required")]
        [StringLength(100, ErrorMessage = "AccountType cannot exceed 100 characters")]
        public string AccountType { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "BuyQuantity must be positive")]
        public double? BuyQuantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "SellQuantity must be positive")]
        public double? SellQuantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "BuyPrice must be positive")]
        public double? BuyPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "SellPrice must be positive")]
        public double? SellPrice { get; set; }

        public DateTime? TradeDate { get; set; }
        public string TradeSecurity { get; set; } = string.Empty;
        public string TradeStatus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Trader is required")]
        public string Trader { get; set; } = string.Empty;

        public string Benchmark { get; set; } = string.Empty;
        public string Book { get; set; } = string.Empty;
    }
}