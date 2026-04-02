using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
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
