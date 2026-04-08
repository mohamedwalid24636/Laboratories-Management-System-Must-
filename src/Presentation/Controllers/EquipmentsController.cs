using Application.DTOs.Equipment;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentsController(IEquipmentService equipmentService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var equipments = await equipmentService.GetAllAsync(cancellationToken);
            return Ok(equipments);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var equipment = await equipmentService.GetByIdAsync(id, cancellationToken);
            if (equipment is null)
                return NotFound();
            return Ok(equipment);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EquipmentCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new EquipmentDto
            {
                Name = createDto.Name
            };

            var result = await equipmentService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create equipment");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EquipmentUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new EquipmentDto
            {
                Id = id,
                Name = updateDto.Name
            };

            var existing = await equipmentService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await equipmentService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update equipment");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await equipmentService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}