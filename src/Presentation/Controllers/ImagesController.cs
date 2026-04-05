using Application.DTOs.Image;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages image uploads and associated data.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController(IImageService imageService) : ControllerBase
    {
        /// <summary>
        /// Uploads a new image for a specific lab.
        /// </summary>
        /// <param name="request">The upload request containing the image file and lab ID.</param>
        /// <returns>The created image details.</returns>
        [HttpPost("upload")]
        [ProducesResponseType(typeof(ImageDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request)
        {
            try
            {
                var uploadedImage = await imageService.UploadImageAsync(request.File, request.LabId);
                return StatusCode(StatusCodes.Status201Created, uploadedImage);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
            catch (Exception ex) { return StatusCode(500, $"Internal server error: {ex.Message}"); }
        }

        /// <summary>
        /// Retrieves all images.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A list of all images.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ImageDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var images = await imageService.GetAllAsync(cancellationToken);
            return Ok(images);
        }

        /// <summary>
        /// Retrieves a specific image by its ID.
        /// </summary>
        /// <param name="id">The unique identifier of the image.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The image details.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ImageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var image = await imageService.GetByIdAsync(id, cancellationToken);
            if (image is null)
                return NotFound();
            return Ok(image);
        }

        /// <summary>
        /// Updates an existing image record.
        /// </summary>
        /// <param name="id">The ID of the image to update.</param>
        /// <param name="updateDto">The updated image information.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated image details.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ImageDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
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

        /// <summary>
        /// Deletes a specific image.
        /// </summary>
        /// <param name="id">The ID of the image to delete.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>No content if successful.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await imageService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
