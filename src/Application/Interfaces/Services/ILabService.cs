using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface ILabService : IGenericService<Lab, int, LabDto>
    {
    }
}
