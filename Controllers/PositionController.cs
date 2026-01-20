using Microsoft.AspNetCore.Mvc;
using TradePositionService.Services;

namespace TradePositionService.Controllers
{
    [ApiController]
    [Route("api/positions")]
    public class PositionController : ControllerBase
    {
        private readonly PositionService _service;

        public PositionController(PositionService service)
        {
            _service = service;
        }

      
        // POST (Not used directly – positions come from trades)
        [HttpPost]
        public IActionResult CreatePosition()
        {
            return BadRequest("Positions are derived from trades");
        }

        // PUT (Not allowed – controlled by DB logic)
        [HttpPut]
        public IActionResult UpdatePosition()
        {
            return BadRequest("Positions cannot be manually updated");
        }
    }
}
