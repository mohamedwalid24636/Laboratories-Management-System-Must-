using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;

namespace Services
{
    public class CategoryService : GenericService<Category, int, CategoryDto>, ICategoryService
    {
        public CategoryService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Category
                  {
                      Id = dto.Id,
                      Name = dto.Name,
                      Discription = dto.Description
                  },
                  entity => new CategoryDto
                  {
                      Id = entity.Id,
                      Name = entity.Name,
                      Description = entity.Discription
                  }
              )
        {
        }
    }
}
