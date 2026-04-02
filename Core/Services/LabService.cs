using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class LabService : GenericService<Lab, int, LabDto>, ILabService
    {
        public LabService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Lab
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Description = dto.Description,
                      Floor = dto.Floor,
                      Code = dto.Code,
                      Capacity = dto.Capacity,
                      AdminId = dto.AdminId,
                      BuildingId = dto.BuildingId,
                      CategoryId = dto.CategoryId
                  },
                  entity => new LabDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      Description = entity.Description,
                      Floor = entity.Floor,
                      Code = entity.Code,
                      Capacity = entity.Capacity,
                      AdminId = entity.AdminId,
                      BuildingId = entity.BuildingId,
                      CategoryId = entity.CategoryId
                  }
              )
        {
        }
    }
}
