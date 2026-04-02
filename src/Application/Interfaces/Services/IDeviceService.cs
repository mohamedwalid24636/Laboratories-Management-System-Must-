using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IDeviceService : IGenericService<Device, int, DeviceDto>
    {
    }
}
