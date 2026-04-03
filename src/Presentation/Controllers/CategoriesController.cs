using Application.DTOs.Category;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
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
        public async Task<IActionResult> Create([FromBody] CategoryCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new CategoryDto
            {
                Id = 0,
                NumberOfLabs = 0,
                Name = createDto.Name,
                Description = createDto.Description
            };
            var result = await categoryService.AddAsync(dto, cancellationToken);

            if (result <= 0)
                return BadRequest("Failed to create category");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var existing = await categoryService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();

            var dto = new CategoryDto
            {
                Id = id,
                NumberOfLabs = existing.NumberOfLabs,
                Name = updateDto.Name,
                Description = updateDto.Description
            };

            var result = await categoryService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update category");

            return Ok(await categoryService.GetByIdAsync(id, cancellationToken));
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
