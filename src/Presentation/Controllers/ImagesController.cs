using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController(IImageService imageService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var images = await imageService.GetAllAsync(cancellationToken);
            return Ok(images);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var image = await imageService.GetByIdAsync(id, cancellationToken);
            if (image is null)
                return NotFound();
            return Ok(image);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ImageDto dto, CancellationToken cancellationToken)
        {
            var result = await imageService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create image");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ImageDto dto, CancellationToken cancellationToken)
        {
            if (dto.Id != 0 && dto.Id != id)
                return BadRequest("Route id does not match payload id");
            dto.Id = id;
            var existing = await imageService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await imageService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update image");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await imageService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
