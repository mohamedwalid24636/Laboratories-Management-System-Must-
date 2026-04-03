using Application.DTOs.Appointment;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var appointments = await appointmentService.GetAllAsync(cancellationToken);
            return Ok(appointments);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var appointment = await appointmentService.GetByIdAsync(id, cancellationToken);
            if (appointment is null)
                return NotFound();
            return Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentCreateDto createDto, CancellationToken cancellationToken)
        {
            var dto = new AppointmentDto
            {
                Date = createDto.Date,
                State = createDto.State,
                Purpose = createDto.Purpose,
                ReservationDate = createDto.ReservationDate,
                TeacherId = createDto.TeacherId,
                LabId = createDto.LabId
            };

            var result = await appointmentService.AddAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to create appointment");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AppointmentUpdateDto updateDto, CancellationToken cancellationToken)
        {
            var dto = new AppointmentDto
            {
                Id = id,
                Date = updateDto.Date,
                State = updateDto.State,
                Purpose = updateDto.Purpose,
                ReservationDate = updateDto.ReservationDate,
                TeacherId = updateDto.TeacherId,
                LabId = updateDto.LabId
            };

            var existing = await appointmentService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
                return NotFound();
            var result = await appointmentService.UpdateAsync(dto, cancellationToken);
            if (result <= 0)
                return BadRequest("Failed to update appointment");
            return Ok(dto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await appointmentService.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
