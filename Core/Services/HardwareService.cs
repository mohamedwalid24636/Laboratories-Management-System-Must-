using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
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
                      AdminId = dto.AdminId
                  },
                  entity => new HardwareDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      AdminId = entity.AdminId
                  }
              )
        {
        }
    }
}
