using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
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
                      AdminId = dto.AdminId
                  },
                  entity => new TimeSlotDto
                  {
                      Id = entity.Id,
                      StartTime = entity.StartTime,
                      EndTime = entity.EndTime,
                      AdminId = entity.AdminId
                  }
              )
        {
        }
    }
}
