
using System.Diagnostics;
using TradePositionService.Models;
using TradePositionService.Repositories;

namespace TradePositionService.Services
{
    public class TradeService
    {
        private readonly TradeRepository _tradeRepository;

        public TradeService(TradeRepository tradeRepository)
        {
            _tradeRepository = tradeRepository;
        }

        public void ProcessTrade(TradeRequest trade)
        {
            // Call repository to insert trade and update positions
            _tradeRepository.SaveTradeAndUpdatePosition(trade);
        }
        public IEnumerable<TradeRequest> GetTrades(string accountId)
        {
            return _tradeRepository.GetTradesByAccount(accountId);
        }

        public IEnumerable<Position> GetPositions(string accountId)
        {
            return _tradeRepository.GetPositionsByAccount(accountId);
        }

    }
}

