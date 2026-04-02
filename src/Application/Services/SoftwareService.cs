using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class SoftwareService : GenericService<Software, int, SoftwareDto>, ISoftwareService
    {
        public SoftwareService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Software
                  {
                      Id = dto.Id,
                      jsonresponse = dto.JsonResponse,
                  },
                  entity => new SoftwareDto
                  {
                      Id = entity.Id,
                      JsonResponse = entity.jsonresponse,
                  }
              )
        {
        }
    }
}
