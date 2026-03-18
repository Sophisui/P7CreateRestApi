using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CurveController : ControllerBase
    {
        private readonly ICurvePointService _service;

        public CurveController(ICurvePointService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            var curves = _service.GetAll();
            return Ok(curves);
        }

        [HttpPost]
        [Route("add")]
        public IActionResult AddCurvePoint([FromBody] CreateCurvePointDTO dto)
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
            var curve = _service.GetById(id);
            if (curve == null) return NotFound();
            return Ok(curve);
        }

        [HttpPut]
        [Route("update/{id}")]
        public IActionResult UpdateCurvePoint(int id, [FromBody] UpdateCurvePointDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.Update(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteCurvePoint(int id)
        {
            _service.Delete(id);
            return Ok(_service.GetAll());
        }
    }
}