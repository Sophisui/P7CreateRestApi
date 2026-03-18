using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TradeController : ControllerBase
    {
        private readonly ITradeService _service;

        public TradeController(ITradeService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            var trades = _service.GetAll();
            if (!trades.Any())
                return NotFound("No Trades found");
            return Ok(trades);
        }

        [HttpPost]
        [Route("add")]
        public IActionResult AddTrade([FromBody] CreateTradeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var created = _service.Create(dto);
            return Ok(created);
        }

        [HttpGet]
        [Route("update/{id}")]
        public IActionResult ShowUpdateForm(int id)
        {
            var trade = _service.GetById(id);
            if (trade == null)
                return NotFound($"Trade with id {id} not found");
            return Ok(trade);
        }

        [HttpPut]
        [Route("update/{id}")]
        public IActionResult UpdateTrade(int id, [FromBody] UpdateTradeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.Update(id, dto);
            if (updated == null)
                return NotFound($"Trade with id {id} not found");
            return Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteTrade(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null)
                return NotFound($"Trade with id {id} not found");
            _service.Delete(id);
            return Ok(_service.GetAll());
        }
    }
}