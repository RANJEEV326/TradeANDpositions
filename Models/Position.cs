namespace TradePositionService.Models
{
    public class Position
    {
        public string AccountId { get; set; }
        public string Instrument { get; set; }
        public int NetQuantity { get; set; }
        public decimal AvgPrice { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
