using Application.DTOs.Building;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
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
        public async Task<IActionResult> Create([FromBody] BuildingCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new BuildingDto
            {
                Id = 0,
                NumberOfLabs = 0,
                NumberOfFloors = createDto.NumberOfFloors,
                Name = createDto.Name,
                Description = createDto.Description,
                FloorDistribution = createDto.FloorDistribution
            };
            var result = await buildingService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create building");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] BuildingUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var existing = await buildingService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var dto = new BuildingDto
            {
                Id = id,
                NumberOfLabs = existing.NumberOfLabs,
                Name = updateDto.Name,
                Description = updateDto.Description,
                FloorDistribution = updateDto.FloorDistribution,
                NumberOfFloors = updateDto.NumberOfFloors
            };

            var result = await buildingService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update building");

            return Ok(await buildingService.GetByIdAsync(id, cancellationToken));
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
