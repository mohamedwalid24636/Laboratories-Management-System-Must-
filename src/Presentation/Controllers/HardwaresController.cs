using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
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
        public async Task<IActionResult> Create([FromBody] HardwareDto dto, CancellationToken cancellationToken)
        {
            var result = await hardwareService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create hardware");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] HardwareDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");
            dto.Id = id;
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
