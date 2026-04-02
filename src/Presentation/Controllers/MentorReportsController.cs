using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MentorReportsController(IMentorReportService mentorReportService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var reports = await mentorReportService.GetAllAsync(cancellationToken);
            return Ok(reports);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var report = await mentorReportService.GetByIdAsync(id, cancellationToken);
            if (report is null)
                return NotFound();
            return Ok(report);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MentorReportDto dto, CancellationToken cancellationToken)
        {
            var result = await mentorReportService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create mentor report");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MentorReportDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");
            dto.Id = id;
            var existing = await mentorReportService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await mentorReportService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update mentor report");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await mentorReportService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
