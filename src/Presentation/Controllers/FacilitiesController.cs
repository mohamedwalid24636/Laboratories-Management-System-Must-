using Application.DTOs.Facility;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacilitiesController(IFacilityService facilityService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var facilities = await facilityService.GetAllAsync(cancellationToken);
            return Ok(facilities);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var facility = await facilityService.GetByIdAsync(id, cancellationToken);

            if (facility is null)
                return NotFound();

            return Ok(facility);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FacilityCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new FacilityDto
            {
                Name = createDto.Name
            };

            var result = await facilityService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create facility");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] FacilityUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new FacilityDto
            {
                Id = id,
                Name = updateDto.Name
            };

            var existing = await facilityService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await facilityService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update facility");

            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await facilityService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
