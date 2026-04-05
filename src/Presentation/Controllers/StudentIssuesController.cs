using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentIssuesController(IStudentIssueService studentIssueService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<StudentIssueDto>>> GetAll(CancellationToken cancellationToken)
        {
            var issues = await studentIssueService.GetStudentsAsync(cancellationToken);
            return issues ;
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
        public async Task<IActionResult> Create([FromBody] StudentIssueDto dto, CancellationToken cancellationToken)
        {
            var result = await studentIssueService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create student issue");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentIssueDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");
            dto.Id = id;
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
