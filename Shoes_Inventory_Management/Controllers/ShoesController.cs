using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIM.Application.Interface;
using SIM.Models.DTOs;

namespace Shoes_Inventory_Management.API.Controllers
{
    [Route("api/shoes")]
    [ApiController]
    [Authorize]
    public class ShoesController : BaseController
    {
        private readonly IShoesService _shoesService;
        public ShoesController(IShoesService shoesService)
        {
            _shoesService = shoesService;
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFilter(string? search, int? pageSize, int? currentPage)
        {
            var shoes = await _shoesService.GetFilterAsync(search, pageSize ?? base.DefaultPageSize,
                currentPage ?? base.DefaultCurrentPage);
            return Ok(shoes);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shoes = await _shoesService.GetAllAsync();
            return Ok(shoes);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var shoe = await _shoesService.GetAsync(id);
            if (shoe == null)
                return NotFound();

            return Ok(shoe);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShoesDTO shoesDto)
        {
            await _shoesService.InsertAsync(shoesDto);
            return Ok(shoesDto);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ShoesDTO shoesDto)
        {
            if (id != shoesDto.ShoeId)
                return BadRequest("Shoes Id mismatch");

            var existing = await _shoesService.GetAsync(id);
            if (existing == null)
                return NotFound();

            await _shoesService.UpdateAsync(shoesDto);
            return Ok(shoesDto);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _shoesService.GetAsync(id);
            if (existing == null)
                return NotFound();

            await _shoesService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromQuery] bool isActive)
        {
            var result = await _shoesService.ChangeStatusAsync(id, isActive);
            if (result == null)
                return NotFound();

            return Ok();
        }

        [HttpGet("status/{isActive:bool}")]
        public async Task<IActionResult> GetByStatus(bool isActive)
        {
            var result = await _shoesService.GetByStatusAsync(isActive);
            return Ok(result);
        }
    }
}
