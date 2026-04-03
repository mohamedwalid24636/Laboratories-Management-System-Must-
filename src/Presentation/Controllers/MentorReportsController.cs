using Application.DTOs.MentorReport;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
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
        public async Task<IActionResult> Create([FromBody] MentorReportCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new MentorReportDto
            {
                State = createDto.State,
                RequiredSoftWare = createDto.RequiredSoftWare,
                RequiredHardWare = createDto.RequiredHardWare,
                CreatedAt = createDto.CreatedAt,
                AdminId = createDto.AdminId,
                TeacherId = createDto.TeacherId
            };

            var result = await mentorReportService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create mentor report");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MentorReportUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new MentorReportDto
            {
                Id = id,
                State = updateDto.State,
                RequiredSoftWare = updateDto.RequiredSoftWare,
                RequiredHardWare = updateDto.RequiredHardWare,
                CreatedAt = updateDto.CreatedAt,
                AdminId = updateDto.AdminId,
                TeacherId = updateDto.TeacherId
            };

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
