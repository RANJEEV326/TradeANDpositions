namespace TradePositionService.Models
{
    public class TradeRequest
    {
        public string TradeId { get; set; }
        public string AccountId { get; set; }
        public string Instrument { get; set; }
        public string Side { get; set; } // BUY / SELL
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime TradeTime { get; set; }
    }
}
