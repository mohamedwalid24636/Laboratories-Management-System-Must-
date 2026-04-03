using Application.DTOs.Appointment;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class AppointmentService : GenericService<Appointment, int, AppointmentDto>, IAppointmentService
    {
        public AppointmentService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Appointment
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
