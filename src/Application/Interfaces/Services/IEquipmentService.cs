using Application.DTOs.Equipment;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IEquipmentService : IGenericService<Equipment, int, EquipmentDto>
    {
    }
}