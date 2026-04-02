using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface ICategoryService : IGenericService<Category, int, CategoryDto>
    {
    }
}
