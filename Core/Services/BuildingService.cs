using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class BuildingService : GenericService<Building, int, BuildingDto>, IBuildingService
    {
        public BuildingService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Building
                  {
                      Id = dto.Id,
                      Location = dto.Location,
                      LabNumber = dto.LabNumber,
                      Name = dto.Name,
                      Description = dto.Description,
                      FloorDistribution = dto.FloorDistribution,
                      AdminId = dto.AdminId
                  },
                  entity => new BuildingDto
                  {
                      Id = entity.Id,
                      Location = entity.Location,
                      LabNumber = entity.LabNumber,
                      Name = entity.Name,
                      Description = entity.Description,
                      FloorDistribution = entity.FloorDistribution,
                      AdminId = entity.AdminId
                  }
              )
        {
        }
    }
}
