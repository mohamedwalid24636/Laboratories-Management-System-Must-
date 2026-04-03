using Application.DTOs.Facility;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class FacilityService : GenericService<Facility, int, FacilityDto>, IFacilityService
    {
        public FacilityService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Facility
                  {
                      Id = dto.Id,
                      Name = dto.Name
                  },
                  entity => new FacilityDto
                  {
                      Id = entity.Id,
                      Name = entity.Name
                  }
              )
        {
        }
    }
}
