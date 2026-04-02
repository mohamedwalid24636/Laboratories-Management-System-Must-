using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class DeviceService : GenericService<Device, int, DeviceDto>, IDeviceService
    {
        public DeviceService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Device
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Status = dto.Status,
                      AdminId = dto.AdminId,
                      LabId = dto.LabId
                  },
                  entity => new DeviceDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      Status = entity.Status,
                      AdminId = entity.AdminId,
                      LabId = entity.LabId
                  }
              )
        {
        }
    }
}
