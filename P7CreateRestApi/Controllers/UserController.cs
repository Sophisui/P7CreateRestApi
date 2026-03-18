using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("list")]
        public IActionResult Home()
        {
            var users = _service.GetAll();
            if (!users.Any())
                return NotFound("No Users found");
            return Ok(users);
        }

        [HttpPost]
        [Route("add")]
        public IActionResult AddUser([FromBody] CreateUserDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var created = _service.Create(dto);
            return Ok(created);
        }

        [HttpGet]
        [Route("update/{id}")]
        public IActionResult ShowUpdateForm(string id)
        {
            var user = _service.GetByStringId(id);
            if (user == null)
                return NotFound($"User with id {id} not found");
            return Ok(user);
        }

        [HttpPut]
        [Route("update/{id}")]
        public IActionResult UpdateUser(string id, [FromBody] UpdateUserDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = _service.UpdateByStringId(id, dto);
            if (updated == null)
                return NotFound($"User with id {id} not found");
            return Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteUser(string id)
        {
            var existing = _service.GetByStringId(id);
            if (existing == null)
                return NotFound($"User with id {id} not found");
            _service.DeleteByStringId(id);
            return Ok(_service.GetAll());
        }

        [HttpGet]
        [Route("/secure/article-details")]
        public ActionResult<List<UserDTO>> GetAllUserArticles()
        {
            var users = _service.GetAll().ToList();
            if (!users.Any())
                return NotFound("No Users found");
            return Ok(users);
        }
    }
}