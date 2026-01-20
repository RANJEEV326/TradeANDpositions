
using Microsoft.AspNetCore.Mvc;
using TradePositionService.Models;
using TradePositionService.Services;

namespace TradePositionService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradesController : ControllerBase
    {
        private readonly TradeService _tradeService;

        public TradesController(TradeService tradeService)
        {
            _tradeService = tradeService;
        }

        [HttpPost]
        public IActionResult CreateTrade([FromBody] TradeCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Generate unique TradeId (server-side)
            string tradeId = $"T{DateTime.UtcNow:yyyyMMddHHmmssfff}";

            var trade = new TradeRequest
            {
                TradeId = tradeId,
                AccountId = request.AccountId,
                Instrument = request.Instrument,
                Side = request.Side.ToUpper(),
                Quantity = request.Quantity,
                Price = request.Price,
                TradeTime = DateTime.UtcNow
            };

            // Call service to save trade and update positions
            _tradeService.ProcessTrade(trade);

            // Return response with generated TradeId
            return Ok(new
            {
                message = "Trade processed successfully",
                tradeId = trade.TradeId
            });
        }

        [HttpGet("account/{accountId}/trades")]
        public IActionResult GetTrades(string accountId)
        {
            var trades = _tradeService.GetTrades(accountId);
            return Ok(trades);
        }

        [HttpGet("account/{accountId}/positions")]
        public IActionResult GetPositions(string accountId)
        {
            var positions = _tradeService.GetPositions(accountId);
            return Ok(positions);
        }

    }
}

