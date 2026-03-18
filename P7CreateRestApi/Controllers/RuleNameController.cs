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
    public class RuleNameController : ControllerBase
    {
        private readonly IRuleNameService _service;

        public RuleNameController(IRuleNameService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            var ruleNames = _service.GetAll();
            return Ok(ruleNames);
        }

        [HttpPost]
        [Route("add")]
        public IActionResult AddRuleName([FromBody] CreateRuleNameDTO dto)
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
            var ruleName = _service.GetById(id);
            if (ruleName == null) return NotFound();
            return Ok(ruleName);
        }

        [HttpPut]
        [Route("update/{id}")]
        public IActionResult UpdateRuleName(int id, [FromBody] UpdateRuleNameDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.Update(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteRuleName(int id)
        {
            _service.Delete(id);
            return Ok(_service.GetAll());
        }
    }
}