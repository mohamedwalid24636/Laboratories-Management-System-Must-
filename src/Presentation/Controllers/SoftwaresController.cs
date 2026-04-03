using Application.DTOs.Software;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftwaresController(ISoftwareService softwareService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var softwares = await softwareService.GetAllAsync(cancellationToken);
            return Ok(softwares);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var software = await softwareService.GetByIdAsync(id, cancellationToken);
            if (software is null)
                return NotFound();
            return Ok(software);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SoftwareCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new SoftwareDto
            {
                JsonResponse = createDto.JsonResponse
            };

            var result = await softwareService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create software");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SoftwareUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new SoftwareDto
            {
                Id = id,
                JsonResponse = updateDto.JsonResponse
            };

            var existing = await softwareService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await softwareService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update software");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await softwareService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
