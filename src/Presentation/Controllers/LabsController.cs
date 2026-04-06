using Application.DTOs.Lab;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabsController(ILabService labService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var labs = await labService.GetAllAsync(cancellationToken);
            return Ok(labs);
        }

        [HttpGet("by-category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategoryId(int categoryId, CancellationToken cancellationToken)
        {
            var labs = await labService.GetByCategoryIdAsync(categoryId, cancellationToken);
            return Ok(labs);
        }

        [HttpGet("by-building/{buildingId:int}")]
        public async Task<IActionResult> GetByBuildingId(int buildingId, CancellationToken cancellationToken)
        {
            var labs = await labService.GetByBuildingIdAsync(buildingId, cancellationToken);
            return Ok(labs);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var lab = await labService.GetByIdAsync(id, cancellationToken);

            if (lab is null)
                return NotFound();

            return Ok(lab);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LabCreateDto createDto, CancellationToken cancellationToken)
        {
            var result = await labService.AddAsync(createDto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create lab");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LabUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var existing = await labService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await labService.UpdateAsync(id, updateDto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update lab");

            var updatedLab = await labService.GetByIdAsync(id, cancellationToken);
            return updatedLab is null ? NotFound() : Ok(updatedLab);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await labService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
