using Application.DTOs.Lab;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Exposes endpoints for managing laboratories and querying labs by category or building.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LabsController(ILabService labService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all laboratories.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A list of labs.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LabDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var labs = await labService.GetAllAsync(cancellationToken);
            return Ok(labs);
        }

        /// <summary>
        /// Retrieves laboratories filtered by category id.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A filtered list of labs.</returns>
        [HttpGet("by-category/{categoryId:int}")]
        [ProducesResponseType(typeof(IEnumerable<LabDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCategoryId(int categoryId, CancellationToken cancellationToken)
        {
            var labs = await labService.GetByCategoryIdAsync(categoryId, cancellationToken);
            return Ok(labs);
        }

        /// <summary>
        /// Retrieves laboratories filtered by building id.
        /// </summary>
        /// <param name="buildingId">Building identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A filtered list of labs.</returns>
        [HttpGet("by-building/{buildingId:int}")]
        [ProducesResponseType(typeof(IEnumerable<LabDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByBuildingId(int buildingId, CancellationToken cancellationToken)
        {
            var labs = await labService.GetByBuildingIdAsync(buildingId, cancellationToken);
            return Ok(labs);
        }

        /// <summary>
        /// Retrieves a laboratory by id.
        /// </summary>
        /// <param name="id">Lab identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The lab if found; otherwise not found.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(LabDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var lab = await labService.GetByIdAsync(id, cancellationToken);

            if (lab is null)
                return NotFound();

            return Ok(lab);
        }

        /// <summary>
        /// Creates a new laboratory.
        /// </summary>
        /// <param name="createDto">Payload used to create a lab.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Created on success; bad request when creation fails.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] LabCreateDto createDto, CancellationToken cancellationToken)
        {
            var result = await labService.AddAsync(createDto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create lab");

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Updates an existing laboratory.
        /// </summary>
        /// <param name="id">Lab identifier.</param>
        /// <param name="updateDto">Payload used to update the lab.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The updated lab if successful.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(LabDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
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

        /// <summary>
        /// Deletes a laboratory by id.
        /// </summary>
        /// <param name="id">Lab identifier.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>No content when deleted; not found when the lab does not exist.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await labService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
