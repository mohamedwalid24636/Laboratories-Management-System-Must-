using Application.DTOs.Appointment;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IAppointmentService : IGenericService<Appointment, int, AppointmentDto>
    {
    }
}
