using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface ITimeSlotService : IGenericService<TimeSlot, int, TimeSlotDto>
    {
    }
}
