using Application.DTOs.Device;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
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

        [HttpGet("by-lab/{labId:int}")]
        public async Task<IActionResult> GetByLabId(int labId, CancellationToken cancellationToken)
        {
            var devices = await deviceService.GetByLabIdAsync(labId, cancellationToken);
            return Ok(devices);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DeviceCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new DeviceDto
            {
                Name = createDto.Name,
                Note = createDto.Note,
                Status = createDto.Status,
                LabId = createDto.LabId
            };

            var result = await deviceService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create device");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DeviceUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new DeviceDto
            {
                Id = id,
                Name = updateDto.Name,
                Note = updateDto.Note,
                Status = updateDto.Status,
                LabId = updateDto.LabId
            };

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
