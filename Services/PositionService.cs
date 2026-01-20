using TradePositionService.Models;
using TradePositionService.Repositories;

namespace TradePositionService.Services
{
    public class PositionService
    {
        private readonly PositionRepository _repository;

        public PositionService(PositionRepository repository)
        {
            _repository = repository;
        }
    }

}
