using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IBuildingService : IGenericService<Building, int, BuildingDto>
    {
    }
}
