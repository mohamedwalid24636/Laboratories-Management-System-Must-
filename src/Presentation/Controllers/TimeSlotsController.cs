using Application.DTOs.TimeSlot;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeSlotsController(ITimeSlotService timeSlotService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var timeSlots = await timeSlotService.GetAllAsync(cancellationToken);
            return Ok(timeSlots);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var timeSlot = await timeSlotService.GetByIdAsync(id, cancellationToken);
            if (timeSlot is null)
                return NotFound();
            return Ok(timeSlot);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TimeSlotCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new TimeSlotDto
            {
                StartTime = createDto.StartTime,
                EndTime = createDto.EndTime
            };

            var result = await timeSlotService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create time slot");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TimeSlotUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new TimeSlotDto
            {
                Id = id,
                StartTime = updateDto.StartTime,
                EndTime = updateDto.EndTime
            };

            var existing = await timeSlotService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await timeSlotService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update time slot");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await timeSlotService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
