using Application.DTOs.StudentIssue;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentIssuesController(IStudentIssueService studentIssueService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var issues = await studentIssueService.GetAllAsync(cancellationToken);
            return Ok(issues);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var issue = await studentIssueService.GetByIdAsync(id, cancellationToken);
            if (issue is null)
                return NotFound();
            return Ok(issue);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentIssueCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new StudentIssueDto
            {
                IssueType = createDto.IssueType,
                Description = createDto.Description,
                CreatedAt = createDto.CreatedAt,
                UserId = createDto.UserId
            };

            var result = await studentIssueService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create student issue");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentIssueUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new StudentIssueDto
            {
                Id = id,
                IssueType = updateDto.IssueType,
                Description = updateDto.Description,
                CreatedAt = updateDto.CreatedAt,
                UserId = updateDto.UserId
            };

            var existing = await studentIssueService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await studentIssueService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update student issue");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await studentIssueService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
