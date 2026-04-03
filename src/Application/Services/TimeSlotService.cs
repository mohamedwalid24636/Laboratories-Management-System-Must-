using Application.DTOs.TimeSlot;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class TimeSlotService : GenericService<TimeSlot, int, TimeSlotDto>, ITimeSlotService
    {
        public TimeSlotService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new TimeSlot
                  {
                      Id = dto.Id,
                      StartTime = dto.StartTime,
                      EndTime = dto.EndTime,
                  },
                  entity => new TimeSlotDto
                  {
                      Id = entity.Id,
                      StartTime = entity.StartTime,
                      EndTime = entity.EndTime,
                  }
              )
        {
        }
    }
}
