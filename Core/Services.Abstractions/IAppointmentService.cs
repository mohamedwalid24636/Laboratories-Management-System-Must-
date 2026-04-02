using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IAppointmentService : IGenericService<Appiontment, int, AppointmentDto>
    {
    }
}
