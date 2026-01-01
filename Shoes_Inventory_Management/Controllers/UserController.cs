using Microsoft.AspNetCore.Mvc;
using SIM.Application.Interface;
using SIM.Models.DTOs;

namespace Shoes_Inventory_Management.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFilter(string? search, int? pageSize, int? currentPage)
        {
            var shoes = await _userService.GetFilterAsync(search, pageSize ?? base.DefaultPageSize,
                currentPage ?? base.DefaultCurrentPage);
            return Ok(shoes);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shoes = await _userService.GetAllAsync();
            return Ok(shoes);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userService.GetAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDTO userDto)
        {
            await _userService.InsertAsync(userDto);
            return Ok();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UserDTO userDto)
        {
            if (id != userDto.UserId)
                return BadRequest("User Id mismatch");

            var existing = await _userService.GetAsync(id);
            if (existing == null)
                return NotFound();

            await _userService.UpdateAsync(userDto);
            return Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _userService.GetAsync(id);
            if (existing == null)
                return NotFound();

            await _userService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromQuery] bool isActive)
        {
            var result = await _userService.ChangeStatusAsync(id, isActive);
            if (result == null)
                return NotFound();

            return Ok();
        }

        [HttpGet("status/{isActive:bool}")]
        public async Task<IActionResult> GetByStatus(bool isActive)
        {
            var result = await _userService.GetByStatusAsync(isActive);
            return Ok(result);
        }
    }
}
