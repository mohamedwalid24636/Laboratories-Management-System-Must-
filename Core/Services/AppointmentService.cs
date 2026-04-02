using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class AppointmentService : GenericService<Appiontment, int, AppointmentDto>, IAppointmentService
    {
        public AppointmentService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Appiontment
                  {
                      Id = dto.Id,
                      Date = dto.Date,
                      State = dto.State,
                      Purpose = dto.Purpose,
                      ReservationDate = dto.ReservationDate,
                      TeacherId = dto.TeacherId,
                      LabId = dto.LabId
                  },
                  entity => new AppointmentDto
                  {
                      Id = entity.Id,
                      Date = entity.Date,
                      State = entity.State,
                      Purpose = entity.Purpose,
                      ReservationDate = entity.ReservationDate,
                      TeacherId = entity.TeacherId,
                      LabId = entity.LabId
                  }
              )
        {
        }
    }
}
