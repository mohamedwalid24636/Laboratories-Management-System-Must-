using Application.DTOs.Report;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController(IReportService reportService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var reports = await reportService.GetAllAsync(cancellationToken);
            return Ok(reports);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var report = await reportService.GetByIdAsync(id, cancellationToken);
            if (report is null)
                return NotFound();
            return Ok(report);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReportCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new ReportDto
            {
                Description = createDto.Description,
                Status = createDto.Status,
                Type = createDto.Type,
                Date = createDto.Date,
                UserId = createDto.UserId,
                DeviceId = createDto.DeviceId,
                LabId = createDto.LabId
            };

            var result = await reportService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create report");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReportUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new ReportDto
            {
                Id = id,
                Description = updateDto.Description,
                Status = updateDto.Status,
                Type = updateDto.Type,
                Date = updateDto.Date,
                UserId = updateDto.UserId,
                DeviceId = updateDto.DeviceId,
                LabId = updateDto.LabId
            };

            var existing = await reportService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await reportService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update report");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await reportService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
