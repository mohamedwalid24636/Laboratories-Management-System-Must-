using Application.DTOs.User;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IStudentService
    {
        Task AddStudentAsync(UserCreateDto createStudentDto);
        Task<IEnumerable<UserDto>> GetAllStudentsAsync();
    }
}
