using Application.DTOs.TimeSlot;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface ITimeSlotService : IGenericService<TimeSlot, int, TimeSlotDto>
    {
    }
}
