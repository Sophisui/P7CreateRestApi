namespace P7CreateRestApi.DTO
{
    public class BidListDTO
    {
        public int Id { get; set; }
        public string Account { get; set; } = string.Empty;
        public string BidType { get; set; } = string.Empty;
        public double? BidQuantity { get; set; }
        public double? AskQuantity { get; set; }
        public double? Bid { get; set; }
        public double? Ask { get; set; }
        public string Benchmark { get; set; } = string.Empty;
        public DateTime? BidListDate { get; set; }
        public string Commentary { get; set; } = string.Empty;
    }
}