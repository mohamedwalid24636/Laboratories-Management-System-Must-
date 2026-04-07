using Application.DTOs.Report;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages report resources.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController(IReportService reportService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all reports.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of reports</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var reports = await reportService.GetAllAsync(cancellationToken);
            return Ok(reports);
        }

        /// <summary>
        /// Retrieves reports created by the current authenticated user.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of the current user's reports</response>
        /// <response code="401">If the user is not authenticated or token is invalid</response>
        [Authorize]
        [HttpGet("my")]
        [ProducesResponseType(typeof(IEnumerable<ReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyReports(CancellationToken cancellationToken)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var reports = await reportService.GetByUserIdAsync(userId, cancellationToken);
            return Ok(reports);
        }

        /// <summary>
        /// Retrieves a report by id.
        /// </summary>
        /// <param name="id">Report identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the requested report</response>
        /// <response code="404">If the report is not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ReportDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var report = await reportService.GetByIdAsync(id, cancellationToken);
            if (report is null)
                return NotFound();
            return Ok(report);
        }

        /// <summary>
        /// Creates a new report.
        /// </summary>
        /// <param name="createDto">Report details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="201">Report created successfully</response>
        /// <response code="400">If report creation fails</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] ReportCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new ReportDto
            {
                Description = createDto.Description,
                ImageUrl = createDto.ImageUrl,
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

        /// <summary>
        /// Updates an existing report.
        /// </summary>
        /// <param name="id">Report identifier</param>
        /// <param name="updateDto">Updated report details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Report updated successfully</response>
        /// <response code="400">If update operation fails</response>
        /// <response code="404">If the report is not found</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ReportDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] ReportUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new ReportDto
            {
                Id = id,
                Description = updateDto.Description,
                ImageUrl = updateDto.ImageUrl,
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

        /// <summary>
        /// Deletes a report by id.
        /// </summary>
        /// <param name="id">Report identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="204">Report deleted successfully</response>
        /// <response code="404">If the report is not found</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await reportService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(ClaimTypes.Name)
                ?? User.FindFirstValue(ClaimTypes.Sid)
                ?? User.FindFirstValue("sub");

            return int.TryParse(userIdClaim, out userId);
        }
    }
}
