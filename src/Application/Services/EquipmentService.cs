using Application.DTOs.Equipment;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class EquipmentService : GenericService<Equipment, int, EquipmentDto>, IEquipmentService
    {
        public EquipmentService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Equipment
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                  },
                  entity => new EquipmentDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                  }
              )
        {
        }
    }
}