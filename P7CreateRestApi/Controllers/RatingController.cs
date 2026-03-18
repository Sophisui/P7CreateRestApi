using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _service;

        public RatingController(IRatingService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            var ratings = _service.GetAll();
            if (!ratings.Any())
                return NotFound("No Ratings found");
            return Ok(ratings);
        }

        [HttpPost]
        [Route("add")]
        public IActionResult AddRating([FromBody] CreateRatingDTO dto)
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
            var rating = _service.GetById(id);
            if (rating == null)
                return NotFound($"Rating with id {id} not found");
            return Ok(rating);
        }

        [HttpPut]
        [Route("update/{id}")]
        public IActionResult UpdateRating(int id, [FromBody] UpdateRatingDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.Update(id, dto);
            if (updated == null)
                return NotFound($"Rating with id {id} not found");
            return Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteRating(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null)
                return NotFound($"Rating with id {id} not found");
            _service.Delete(id);
            return Ok(_service.GetAll());
        }
    }
}