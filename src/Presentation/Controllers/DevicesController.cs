using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController(IDeviceService deviceService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var devices = await deviceService.GetAllAsync(cancellationToken);
            return Ok(devices);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var device = await deviceService.GetByIdAsync(id, cancellationToken);

            if (device is null)
                return NotFound();

            return Ok(device);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DeviceDto dto, CancellationToken cancellationToken)
        {
            var result = await deviceService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create device");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DeviceDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");

            dto.Id = id;

            var existing = await deviceService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await deviceService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update device");

            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await deviceService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
