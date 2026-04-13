using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUserRepository _userRepository;

        public StudentService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task AddStudentAsync(UserCreateDto createStudentDto)
        {
            var student = new User
            {
                Email = createStudentDto.Email,
                UserName = BuildUserName(createStudentDto.Email),
                Name = createStudentDto.Name,
                Role = Domain.Enums.UserRole.Student,
                PasswordHash = "",
                IsEmailVerified = false
            };

            await _userRepository.AddAsync(student);
            await _userRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<UserDto>> GetAllStudentsAsync()
        {
            var students = await _userRepository.GetUsersByRoleAsync(Domain.Enums.UserRole.Student);
            return students.Select(s => new UserDto
            {
                Id = s.Id,
                Email = s.Email,
                UserName = s.UserName,
                Name = s.Name,
                Role = s.Role.ToString()
            });
        }

        private static string BuildUserName(string email)
        {
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex] : email;
        }
    }
}
