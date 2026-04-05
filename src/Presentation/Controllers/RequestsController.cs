using Application.DTOs.Request;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController(IRequestService requestService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var requests = await requestService.GetAllAsync(cancellationToken);
            return Ok(requests);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var request = await requestService.GetByIdAsync(id, cancellationToken);
            if (request is null)
                return NotFound();
            return Ok(request);
        }

        [HttpPost]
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

        [HttpPut("{id:int}")]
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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await requestService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
