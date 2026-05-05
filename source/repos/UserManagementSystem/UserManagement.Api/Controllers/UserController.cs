using Microsoft.AspNetCore.Mvc;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces;

namespace UserManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IGenericRepository<User> _repository;
        public UserController(IGenericRepository<User> repository) => _repository = repository;


        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var users = await _repository.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("id")]
        public async Task<ActionResult<User>> GetUser(Guid id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return NotFound("User not Found!");
            return Ok(user);
        }


        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            if (user.Id == Guid.Empty)
            {
                user.Id = Guid.NewGuid();
            }

            await _repository.CreateAsync(user);

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(Guid id, User user)
        {
            if (id != user.Id) return BadRequest("Id in Url not found!");
            await _repository.UpdateAsync(id, user);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var existUser = await _repository.GetByIdAsync(id);
            if (existUser == null) return NotFound("User not Found!");

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
