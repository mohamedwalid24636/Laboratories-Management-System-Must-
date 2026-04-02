using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IAppointmentService : IGenericService<Appointment, int, AppointmentDto>
    {
    }
}
