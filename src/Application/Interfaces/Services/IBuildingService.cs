using Application.DTOs.Building;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IBuildingService : IGenericService<Building, int, BuildingDto>
    {
    }
}
