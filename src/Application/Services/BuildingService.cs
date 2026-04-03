using Application.DTOs.Building;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class BuildingService : GenericService<Building, int, BuildingDto>, IBuildingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BuildingService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Building
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Description = dto.Description,
                      FloorDistribution = dto.FloorDistribution,
                      NumberOfFloors = dto.NumberOfFloors,
                  },
                  entity => new BuildingDto
                  {
                      Id = entity.Id,
                      NumberOfLabs = entity.labs.Count,
                      Name = entity.Name,
                      Description = entity.Description,
                      FloorDistribution = entity.FloorDistribution,
                      NumberOfFloors = entity.NumberOfFloors,
                  }
              )
        {
            _unitOfWork = unitOfWork;
        }

        public new async Task<IEnumerable<BuildingDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var buildingRepo = _unitOfWork.GetRepository<Building, int>();
            var labRepo = _unitOfWork.GetRepository<Lab, int>();

            var buildings = await buildingRepo.GetAllAsync();
            var labs = await labRepo.GetAllAsync();

            var labCountsByBuildingId = labs
                .GroupBy(l => l.BuildingId)
                .ToDictionary(group => group.Key, group => group.Count());

            return buildings.Select(entity => new BuildingDto
            {
                Id = entity.Id,
                NumberOfLabs = labCountsByBuildingId.TryGetValue(entity.Id, out var count) ? count : 0,
                Name = entity.Name,
                Description = entity.Description,
                FloorDistribution = entity.FloorDistribution,
                NumberOfFloors = entity.NumberOfFloors,
            });
        }

        public new async Task<BuildingDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var buildingRepo = _unitOfWork.GetRepository<Building, int>();
            var labRepo = _unitOfWork.GetRepository<Lab, int>();

            var entity = await buildingRepo.GetByIdAsync(id);
            if (entity is null)
                return null;

            var labs = await labRepo.GetAllAsync();
            var numberOfLabs = labs.Count(l => l.BuildingId == id);

            return new BuildingDto
            {
                Id = entity.Id,
                NumberOfLabs = numberOfLabs,
                Name = entity.Name,
                Description = entity.Description,
                FloorDistribution = entity.FloorDistribution,
                NumberOfFloors = entity.NumberOfFloors,
            };
        }
    }
}
