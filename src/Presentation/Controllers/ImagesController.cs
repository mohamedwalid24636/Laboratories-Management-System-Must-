using Application.DTOs.Image;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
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
        public async Task<IActionResult> Create([FromBody] ImageCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new ImageDto
            {
                ImgUrl = createDto.ImgUrl,
                LabId = createDto.LabId
            };

            var result = await imageService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create image");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ImageUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new ImageDto
            {
                Id = id,
                ImgUrl = updateDto.ImgUrl,
                LabId = updateDto.LabId
            };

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
