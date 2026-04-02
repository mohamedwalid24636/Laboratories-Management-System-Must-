using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IFacilityService : IGenericService<Facility, int, FacilityDto>
    {
    }
}
