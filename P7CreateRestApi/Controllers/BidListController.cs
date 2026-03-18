using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BidListController : ControllerBase
    {
        private readonly IBidListService _service;
        private readonly ILogger _logger;

        public BidListController(IBidListService service, ILogger logger)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BidListDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<BidListDTO> GetById(int id)
        {
            var result = _service.GetById(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<BidListDTO> Create([FromBody] CreateBidListDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var created = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public ActionResult<BidListDTO> Update(int id, [FromBody] UpdateBidListDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.Update(id, dto);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}