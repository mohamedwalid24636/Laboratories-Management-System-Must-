using Application.DTOs.Device;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IDeviceService : IGenericService<Device, int, DeviceDto>
    {
    }
}
