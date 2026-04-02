using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuildingsController(IBuildingService buildingService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var buildings = await buildingService.GetAllAsync(cancellationToken);
            return Ok(buildings);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var building = await buildingService.GetByIdAsync(id, cancellationToken);

            if (building is null)
                return NotFound();

            return Ok(building);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BuildingDto dto, CancellationToken cancellationToken)
        {
            var result = await buildingService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create building");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] BuildingDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");

            dto.Id = id;

            var existing = await buildingService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await buildingService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update building");

            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await buildingService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
