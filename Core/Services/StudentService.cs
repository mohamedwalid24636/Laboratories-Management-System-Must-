using AutoMapper;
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
    public class StudentService(IUnitOfWork _unitOfWork, IMapper _mapper) : GenericService<User, int, UserDto>( _unitOfWork, _mapper) , IStudentService 
    {

    }
}
