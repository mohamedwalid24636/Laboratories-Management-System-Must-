using Application.DTOs.Software;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class SoftwareService : GenericService<Software, int, SoftwareDto>, ISoftwareService
    {
        public SoftwareService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Software
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                  },
                  entity => new SoftwareDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                  }
              )
        {
        }
    }
}
