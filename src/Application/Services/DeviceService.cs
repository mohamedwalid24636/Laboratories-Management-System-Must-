using Application.DTOs.Device;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class DeviceService : GenericService<Device, int, DeviceDto>, IDeviceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeviceService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Device
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Note = dto.Note,
                      Status = dto.Status,
                      LabId = dto.LabId
                  },
                  entity => new DeviceDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      Note = entity.Note,
                      Status = entity.Status,
                      LabId = entity.LabId
                  }
              )
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DeviceDto>> GetByLabIdAsync(int labId, CancellationToken cancellationToken = default)
        {
            var repository = _unitOfWork.GetRepository<Device, int>();
            var devices = await repository.FindAsync(device => device.LabId == labId);

            return devices.Select(entity => new DeviceDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Note = entity.Note,
                Status = entity.Status,
                LabId = entity.LabId
            });
        }
    }
}
