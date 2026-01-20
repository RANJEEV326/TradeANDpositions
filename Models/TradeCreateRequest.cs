using System.ComponentModel.DataAnnotations;

namespace TradePositionService.Models
{
    public class TradeCreateRequest
    {
        [Required]
        public string AccountId { get; set; }

        [Required]
        public string Instrument { get; set; }

        [Required]
        public string Side { get; set; } // BUY / SELL

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}


