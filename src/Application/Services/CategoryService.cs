using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Services
{
    public class CategoryService : GenericService<Category, int, CategoryDto>, ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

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
                      NumberOfLabs = entity.Labs.Count,
                      Name = entity.Name,
                      Description = entity.Discription
                  }
              )
        {
            _unitOfWork = unitOfWork;
        }

        public new async Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categoryRepo = _unitOfWork.GetRepository<Category, int>();
            var labRepo = _unitOfWork.GetRepository<Lab, int>();

            var categories = await categoryRepo.GetAllAsync();
            var labs = await labRepo.GetAllAsync();

            var labCountsByCategoryId = labs
                .GroupBy(l => l.CategoryId)
                .ToDictionary(group => group.Key, group => group.Count());

            return categories.Select(entity => new CategoryDto
            {
                Id = entity.Id,
                NumberOfLabs = labCountsByCategoryId.TryGetValue(entity.Id, out var count) ? count : 0,
                Name = entity.Name,
                Description = entity.Discription
            });
        }

        public new async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var categoryRepo = _unitOfWork.GetRepository<Category, int>();
            var labRepo = _unitOfWork.GetRepository<Lab, int>();

            var entity = await categoryRepo.GetByIdAsync(id);
            if (entity is null)
                return null;

            var labs = await labRepo.GetAllAsync();
            var numberOfLabs = labs.Count(l => l.CategoryId == id);

            return new CategoryDto
            {
                Id = entity.Id,
                NumberOfLabs = numberOfLabs,
                Name = entity.Name,
                Description = entity.Discription
            };
        }
    }
}
