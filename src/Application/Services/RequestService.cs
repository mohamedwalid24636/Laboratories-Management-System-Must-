using Application.DTOs.Request;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class RequestService : GenericService<Request, int, RequestDto>, IRequestService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RequestService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Request
                  {
                      Id = dto.Id,
                      Description = dto.Description,
                      HardwareNeeded = dto.HardwareNeeded,
                      SoftwareNeeded = dto.SoftwareNeeded,
                      Status = dto.Status,
                      Date = dto.Date,
                      UserId = dto.UserId,
                      DeviceId = dto.DeviceId,
                      LabId = dto.LabId
                  },
                  entity => new RequestDto
                  {
                      Id = entity.Id,
                      Description = entity.Description,
                      HardwareNeeded = entity.HardwareNeeded,
                      SoftwareNeeded = entity.SoftwareNeeded,
                      Status = entity.Status,
                      Date = entity.Date,
                      UserId = entity.UserId,
                      DeviceId = entity.DeviceId,
                      LabId = entity.LabId
                  }
              )
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RequestDto>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<Request, int>();
            var entities = await repo.FindAsync(r => r.UserId == userId);

            return entities.Select(entity => new RequestDto
            {
                Id = entity.Id,
                Description = entity.Description,
                HardwareNeeded = entity.HardwareNeeded,
                SoftwareNeeded = entity.SoftwareNeeded,
                Status = entity.Status,
                Date = entity.Date,
                UserId = entity.UserId,
                DeviceId = entity.DeviceId,
                LabId = entity.LabId
            });
        }
    }
}
