using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class StudentService : GenericService<User, int, UserDto>, IStudentService
    {
        public StudentService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new User { Id = dto.Id, Name = dto.Name, Email = dto.Email, Role = dto.Role },
                  entity => new UserDto { Id = entity.Id, Name = entity.Name, Email = entity.Email, Role = entity.Role }
              )
        {
        }
    }
}
