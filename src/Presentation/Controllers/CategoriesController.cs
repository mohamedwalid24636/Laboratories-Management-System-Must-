using Application.DTOs.Category;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages category resources.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of categories</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var categories = await categoryService.GetAllAsync(cancellationToken);
            return Ok(categories);
        }

        /// <summary>
        /// Retrieves a category by id.
        /// </summary>
        /// <param name="id">Category identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the requested category</response>
        /// <response code="404">If the category is not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var category = await categoryService.GetByIdAsync(id, cancellationToken);

            if (category is null)
                return NotFound();

            return Ok(category);
        }

        /// <summary>
        /// Creates a new category.
        /// </summary>
        /// <param name="createDto">Category details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="201">Category created successfully</response>
        /// <response code="400">If category creation fails</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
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

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        /// <param name="id">Category identifier</param>
        /// <param name="updateDto">Updated category details</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Category updated successfully</response>
        /// <response code="400">If update operation fails</response>
        /// <response code="404">If the category is not found</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

        /// <summary>
        /// Deletes a category by id.
        /// </summary>
        /// <param name="id">Category identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="204">Category deleted successfully</response>
        /// <response code="404">If the category is not found</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await categoryService.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
