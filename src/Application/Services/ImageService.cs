using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class ImageService : GenericService<Image, int, ImageDto>, IImageService
    {
        public ImageService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Image
                  {
                      Id = dto.Id,
                      ImgUrl = dto.ImgUrl,
                      LabId = dto.LabId
                  },
                  entity => new ImageDto
                  {
                      Id = entity.Id,
                      ImgUrl = entity.ImgUrl,
                      LabId = entity.LabId
                  }
              )
        {
        }
    }
}
