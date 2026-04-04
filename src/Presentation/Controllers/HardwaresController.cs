using Application.DTOs.Hardware;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HardwaresController(IHardwareService hardwareService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var hardwares = await hardwareService.GetAllAsync(cancellationToken);
            return Ok(hardwares);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var hardware = await hardwareService.GetByIdAsync(id, cancellationToken);
            if (hardware is null)
                return NotFound();
            return Ok(hardware);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HardwareCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new HardwareDto
            {
                Name = createDto.Name,
                Count = createDto.Count,
                Status = createDto.Status
            };

            var result = await hardwareService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create hardware");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] HardwareUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new HardwareDto
            {
                Id = id,
                Name = updateDto.Name,
                Count = updateDto.Count,
                Status = updateDto.Status
            };

            var existing = await hardwareService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await hardwareService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update hardware");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await hardwareService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
