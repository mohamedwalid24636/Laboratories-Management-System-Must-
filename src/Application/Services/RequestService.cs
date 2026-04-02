using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class RequestService : GenericService<Request, int, RequestDto>, IRequestService
    {
        public RequestService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Request
                  {
                      Id = dto.Id,
                      Description = dto.Description,
                      Status = dto.Status,
                      Date = dto.Date,
                      UserId = dto.UserId,
                      DeviceId = dto.DeviceId
                  },
                  entity => new RequestDto
                  {
                      Id = entity.Id,
                      Description = entity.Description,
                      Status = entity.Status,
                      Date = entity.Date,
                      UserId = entity.UserId,
                      DeviceId = entity.DeviceId
                  }
              )
        {
        }
    }
}
