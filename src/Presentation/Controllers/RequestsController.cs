using Application.DTOs.Request;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages request resources.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController(IRequestService requestService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all requests.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of requests</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RequestDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var requests = await requestService.GetAllAsync(cancellationToken);
            return Ok(requests);
        }

        /// <summary>
        /// Retrieves a request by id.
        /// </summary>
        /// <param name="id">Request identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the requested request</response>
        /// <response code="404">If the request is not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var request = await requestService.GetByIdAsync(id, cancellationToken);
            if (request is null)
                return NotFound();
            return Ok(request);
        }

        /// <summary>
        /// Creates a new request.
        /// </summary>
        /// <param name="createDto">Request details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="201">Request created successfully</response>
        /// <response code="400">If request creation fails</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] RequestCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new RequestDto
            {
                Description = createDto.Description,
                HardwareNeeded = createDto.HardwareNeeded,
                SoftwareNeeded = createDto.SoftwareNeeded,
                Status = createDto.Status,
                Date = createDto.Date,
                UserId = createDto.UserId,
                DeviceId = createDto.DeviceId
            };

            var result = await requestService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create request");
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Updates an existing request.
        /// </summary>
        /// <param name="id">Request identifier</param>
        /// <param name="updateDto">Updated request details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Request updated successfully</response>
        /// <response code="400">If update operation fails</response>
        /// <response code="404">If the request is not found</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(RequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] RequestUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new RequestDto
            {
                Id = id,
                Description = updateDto.Description,
                HardwareNeeded = updateDto.HardwareNeeded,
                SoftwareNeeded = updateDto.SoftwareNeeded,
                Status = updateDto.Status,
                Date = updateDto.Date,
                UserId = updateDto.UserId,
                DeviceId = updateDto.DeviceId
            };

            var existing = await requestService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await requestService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update request");
            return Ok(dto);
        }

        /// <summary>
        /// Deletes a request by id.
        /// </summary>
        /// <param name="id">Request identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="204">Request deleted successfully</response>
        /// <response code="404">If the request is not found</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await requestService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
