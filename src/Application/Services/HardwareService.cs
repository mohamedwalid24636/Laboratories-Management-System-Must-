using Application.DTOs.Hardware;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class HardwareService : GenericService<Hardware, int, HardwareDto>, IHardwareService
    {
        public HardwareService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Hardware
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Count = dto.Count,
                      Status = dto.Status,
                  },
                  entity => new HardwareDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      Count = entity.Count,
                      Status = entity.Status,
                  }
              )
        {
        }
    }
}
