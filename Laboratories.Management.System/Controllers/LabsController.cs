using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabsController(ILabService labService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var labs = await labService.GetAllAsync(cancellationToken);
            return Ok(labs);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var lab = await labService.GetByIdAsync(id, cancellationToken);

            if (lab is null)
                return NotFound();

            return Ok(lab);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LabDto dto, CancellationToken cancellationToken)
        {
            var result = await labService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create lab");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LabDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");

            dto.Id = id;

            var existing = await labService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await labService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update lab");

            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await labService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
