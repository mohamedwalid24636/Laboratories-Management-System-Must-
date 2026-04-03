using Application.DTOs.Facility;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IFacilityService : IGenericService<Facility, int, FacilityDto>
    {
    }
}
