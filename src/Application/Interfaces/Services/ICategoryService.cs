using Application.DTOs.Category;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface ICategoryService : IGenericService<Category, int, CategoryDto>
    {
    }
}
