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
                  dto => new User { Name = dto.Name, Email = dto.Email, Role = dto.Role },
                  entity => new UserDto { Name = entity.Name, Email = entity.Email, Role = entity.Role }
              )
        {
        }
    }
}
