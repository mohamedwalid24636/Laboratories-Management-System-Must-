using Application.DTOs.Building;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages building resources.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BuildingsController(IBuildingService buildingService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all buildings.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of buildings</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BuildingDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var buildings = await buildingService.GetAllAsync(cancellationToken);
            return Ok(buildings);
        }

        /// <summary>
        /// Retrieves a building by id.
        /// </summary>
        /// <param name="id">Building identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the requested building</response>
        /// <response code="404">If the building is not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BuildingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var building = await buildingService.GetByIdAsync(id, cancellationToken);

            if (building is null)
                return NotFound();

            return Ok(building);
        }

        /// <summary>
        /// Creates a new building.
        /// </summary>
        /// <param name="createDto">Building details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="201">Building created successfully</response>
        /// <response code="400">If building creation fails</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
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

        /// <summary>
        /// Updates an existing building.
        /// </summary>
        /// <param name="id">Building identifier</param>
        /// <param name="updateDto">Updated building details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Building updated successfully</response>
        /// <response code="400">If update operation fails</response>
        /// <response code="404">If the building is not found</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(BuildingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

        /// <summary>
        /// Deletes a building by id.
        /// </summary>
        /// <param name="id">Building identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="204">Building deleted successfully</response>
        /// <response code="404">If the building is not found</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await buildingService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
