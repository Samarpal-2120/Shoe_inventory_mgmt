using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIM.Application;
using SIM.Application.Interface;
using SIM.Models.DTOs;

namespace Shoes_Inventory_Management.API.Controllers
{
    [Route("api/variant")]
    [ApiController]
    [Authorize]
    public class VariantController : BaseController
    {
        private readonly IVariantService _variantService;
        public VariantController(IVariantService variantService)
        {
            _variantService = variantService;
        }

        [HttpGet("{variantId:guid}")]
        public async Task<IActionResult> GetById(Guid variantId)
        {
            var variant = await _variantService.GetAsync(variantId);
            if (variant == null)
                return NotFound();
            return Ok(variant);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFilter(string? search, int? pageSize, int? currentPage)
        {
            var shoes = await _variantService.GetFilterAsync(search, pageSize ?? base.DefaultPageSize,
                currentPage ?? base.DefaultCurrentPage);
            return Ok(shoes);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shoes = await _variantService.GetAllAsync();
            return Ok(shoes);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VariantDTO variantDTO)
        {
            await _variantService.InsertAsync(variantDTO);
            return Ok(variantDTO);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] VariantDTO variantDTO)
        {
            if (id != variantDTO.VariantId)
                return BadRequest("Variant Id mismatch");

            var existing = await _variantService.GetAsync(id);
            if (existing == null)
                return NotFound();

            await _variantService.UpdateAsync(variantDTO);
            return Ok(variantDTO);
        }

        [HttpDelete("{variantId:guid}")]
        public async Task<IActionResult> Delete(Guid variantId)
        {
            await _variantService.DeleteAsync(variantId);
            return NoContent();
        }

        [HttpPut("{variantId:guid}/status")]
        public async Task<IActionResult> ChangeStatus(Guid variantId, [FromQuery] bool isActive)
        {
            var result = await _variantService.ChangeStatusAsync(variantId, isActive);
            if (result == null)
                return NotFound();
            return Ok();
        }

        [HttpGet("status/{isActive:bool}")]
        public async Task<IActionResult> GetByStatus(bool isActive)
        {
            var result = await _variantService.GetByStatusAsync(isActive);
            return Ok(result);
        }
    }
}
