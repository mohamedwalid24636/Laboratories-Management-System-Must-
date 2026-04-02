using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var categories = await categoryService.GetAllAsync(cancellationToken);
            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var category = await categoryService.GetByIdAsync(id, cancellationToken);

            if (category is null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto, CancellationToken cancellationToken)
        {
            var result = await categoryService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create category");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");

            dto.Id = id;

            var existing = await categoryService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var result = await categoryService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update category");

            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await categoryService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
