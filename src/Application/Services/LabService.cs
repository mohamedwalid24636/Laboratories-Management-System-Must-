using Application.DTOs.Device;
using Application.DTOs.Equipment;
using Application.DTOs.Facility;
using Application.DTOs.Hardware;
using Application.DTOs.Lab;
using Application.DTOs.Software;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;

namespace Application.Services
{
    public class LabService(IUnitOfWork unitOfWork, ILabReadRepository labReadRepository) : ILabService
    {
        public async Task<IEnumerable<LabDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var labs = await labReadRepository.GetAllAsync(cancellationToken);
            return labs.Select(MapToDto);
        }

        public async Task<IEnumerable<LabDto>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            var labs = await labReadRepository.GetByCategoryIdAsync(categoryId, cancellationToken);
            return labs.Select(MapToDto);
        }

        public async Task<IEnumerable<LabDto>> GetByBuildingIdAsync(int buildingId, CancellationToken cancellationToken = default)
        {
            var labs = await labReadRepository.GetByBuildingIdAsync(buildingId, cancellationToken);
            return labs.Select(MapToDto);
        }

        public async Task<LabDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var lab = await labReadRepository.GetByIdAsync(id, cancellationToken);
            return lab is null ? null : MapToDto(lab);
        }

        public async Task<int> AddAsync(LabCreateDto dto, CancellationToken cancellationToken = default)
        {
            var entity = MapToEntity(dto);
            var repository = unitOfWork.GetRepository<Lab, int>();

            await repository.AddAsync(entity);
            return await unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(int id, LabUpdateDto dto, CancellationToken cancellationToken = default)
        {
            var deviceRepository = unitOfWork.GetRepository<Device, int>();
            var existing = await labReadRepository.GetByIdForDeleteAsync(id, cancellationToken);

            if (existing is null)
                return 0;

            // Remove existing collections smartly to avoid PK conflicts

            // Images: safe to clear and recreate since they have auto-increment IDs
            existing.Images.Clear();

            var entity = MapToEntity(dto, id);

            // Map scalar properties
            existing.Name = entity.Name;
            existing.Description = entity.Description;
            existing.Floor = entity.Floor;
            existing.Capacity = entity.Capacity;
            existing.BuildingId = entity.BuildingId;
            existing.CategoryId = entity.CategoryId;

            var targetDevicesCount = Math.Max(dto.DevicesCount, 0);
            var currentDevicesCount = existing.Devices.Count;

            if (targetDevicesCount > currentDevicesCount)
            {
                var maxDeviceOrder = existing.Devices
                    .Select(GetDeviceOrder)
                    .Where(order => order > 0)
                    .DefaultIfEmpty(0)
                    .Max();

                var nextDeviceOrder = Math.Max(currentDevicesCount, maxDeviceOrder) + 1;
                var devicesToCreateCount = targetDevicesCount - currentDevicesCount;

                for (var index = 0; index < devicesToCreateCount; index++)
                {
                    existing.Devices.Add(new Device
                    {
                        Name = $"PC-{(nextDeviceOrder + index):D2}-{existing.Name}",
                        Note = string.Empty,
                        Status = DeviceStatus.Available,
                        LabId = id
                    });
                }
            }
            else if (targetDevicesCount < currentDevicesCount)
            {
                var devicesToDeleteCount = currentDevicesCount - targetDevicesCount;
                var devicesToDelete = existing.Devices
                    .OrderBy(GetDeviceOrder)
                    .ThenBy(device => device.Id)
                    .Reverse()
                    .Take(devicesToDeleteCount)
                    .ToList();

                foreach (var device in devicesToDelete)
                {
                    deviceRepository.Delete(device);
                    existing.Devices.Remove(device);
                }
            }

            // Re-attach Images
            foreach (var image in entity.Images)
            {
                image.LabId = id;
                existing.Images.Add(image);
            }

            // Sync LabFacilities to avoid Composite PK conflicts
            var newFacilityIds = entity.LabFacilities.Select(lf => lf.FacilityId).ToList();
            var facilitiesToRemove = existing.LabFacilities.Where(lf => !newFacilityIds.Contains(lf.FacilityId)).ToList();

            foreach (var toRemove in facilitiesToRemove)
                existing.LabFacilities.Remove(toRemove);

            var existingFacilityIds = existing.LabFacilities.Select(lf => lf.FacilityId).ToList();
            var facilitiesToAdd = entity.LabFacilities.Where(lf => !existingFacilityIds.Contains(lf.FacilityId)).ToList();

            foreach (var toAdd in facilitiesToAdd)
            {
                toAdd.LabId = id;
                existing.LabFacilities.Add(toAdd);
            }

            var newSoftwareIds = entity.LabSoftwares.Select(ls => ls.SoftwareId).ToList();
            var softwaresToRemove = existing.LabSoftwares.Where(ls => !newSoftwareIds.Contains(ls.SoftwareId)).ToList();

            foreach (var toRemove in softwaresToRemove)
                existing.LabSoftwares.Remove(toRemove);

            var existingSoftwareIds = existing.LabSoftwares.Select(ls => ls.SoftwareId).ToList();
            var softwaresToAdd = entity.LabSoftwares.Where(ls => !existingSoftwareIds.Contains(ls.SoftwareId)).ToList();

            foreach (var toAdd in softwaresToAdd)
            {
                toAdd.LabId = id;
                existing.LabSoftwares.Add(toAdd);
            }

            var newHardwareIds = entity.LabHardwares.Select(lh => lh.HardwareId).ToList();
            var hardwaresToRemove = existing.LabHardwares.Where(lh => !newHardwareIds.Contains(lh.HardwareId)).ToList();

            foreach (var toRemove in hardwaresToRemove)
                existing.LabHardwares.Remove(toRemove);

            var existingHardwareIds = existing.LabHardwares.Select(lh => lh.HardwareId).ToList();
            var hardwaresToAdd = entity.LabHardwares.Where(lh => !existingHardwareIds.Contains(lh.HardwareId)).ToList();

            foreach (var toAdd in hardwaresToAdd)
            {
                toAdd.LabId = id;
                existing.LabHardwares.Add(toAdd);
            }

            var newEquipmentIds = entity.LabEquipments.Select(le => le.EquipmentId).ToList();
            var equipmentsToRemove = existing.LabEquipments.Where(le => !newEquipmentIds.Contains(le.EquipmentId)).ToList();

            foreach (var toRemove in equipmentsToRemove)
                existing.LabEquipments.Remove(toRemove);

            var existingEquipmentIds = existing.LabEquipments.Select(le => le.EquipmentId).ToList();
            var equipmentsToAdd = entity.LabEquipments.Where(le => !existingEquipmentIds.Contains(le.EquipmentId)).ToList();

            foreach (var toAdd in equipmentsToAdd)
            {
                toAdd.LabId = id;
                existing.LabEquipments.Add(toAdd);
            }

            // DO NOT call repository.Update(existing);
            // existing is tracked, so its changes will be saved natively with SaveChanges().
            var affectedRows = await unitOfWork.SaveChangesAsync();

            // If payload matches current state, EF may report 0 affected rows.
            // The update is still valid because the target lab exists and no error occurred.
            return affectedRows > 0 ? affectedRows : 1;
        }

        private static int GetDeviceOrder(Device device)
        {
            if (string.IsNullOrWhiteSpace(device.Name))
                return int.MaxValue;

            var nameParts = device.Name.Split('-', 3, StringSplitOptions.TrimEntries);
            return nameParts.Length >= 2 && int.TryParse(nameParts[1], out var order)
                ? order
                : int.MaxValue;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var labRepository = unitOfWork.GetRepository<Lab, int>();
            var deviceRepository = unitOfWork.GetRepository<Device, int>();
            var requestRepository = unitOfWork.GetRepository<Request, int>();
            var reportRepository = unitOfWork.GetRepository<Report, int>();
            var entity = await labReadRepository.GetByIdForDeleteAsync(id, cancellationToken);

            if (entity is null)
                return false;


            foreach (var request in entity.Requests)
                requestRepository.Delete(request);

            foreach (var device in entity.Devices)
                deviceRepository.Delete(device);

            var reports = await reportRepository.FindAsync(report => report.LabId == id);
            foreach (var report in reports)
                reportRepository.Delete(report);

            labRepository.Delete(entity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }

        private static Lab MapToEntity(LabCreateDto dto)
        {
            return MapToEntityInternal(
                id: 0,
                name: dto.Name,
                description: dto.Description,
                floor: dto.Floor,
                capacity: dto.Capacity,
                buildingId: dto.BuildingId,
                categoryId: dto.CategoryId,
                devicesCount: dto.DevicesCount,
                softwareIds: dto.SoftwareIds,
                softwares: dto.Softwares,
                hardwareIds: dto.HardwareIds,
                hardwares: dto.Hardwares,
                equipmentIds: dto.EquipmentIds,
                equipments: dto.Equipments,
                imageUrls: dto.ImageUrls,
                facilityIds: dto.FacilityIds,
                facilities: dto.Facilities);
        }

        private static Lab MapToEntity(LabUpdateDto dto, int id)
        {
            return MapToEntityInternal(
                id: id,
                name: dto.Name,
                description: dto.Description,
                floor: dto.Floor,
                capacity: dto.Capacity,
                buildingId: dto.BuildingId,
                categoryId: dto.CategoryId,
                devicesCount: dto.DevicesCount,
                softwareIds: dto.SoftwareIds,
                softwares: dto.Softwares,
                hardwareIds: dto.HardwareIds,
                hardwares: dto.Hardwares,
                equipmentIds: dto.EquipmentIds,
                equipments: dto.Equipments,
                imageUrls: dto.ImageUrls,
                facilityIds: dto.FacilityIds,
                facilities: dto.Facilities);
        }

        private static Lab MapToEntityInternal(
            int id,
            string name,
            string description,
            int floor,
            int capacity,
            int buildingId,
            int categoryId,
            int devicesCount,
            ICollection<int> softwareIds,
            ICollection<LabSoftwareInputDto> softwares,
            ICollection<int> hardwareIds,
            ICollection<LabHardwareInputDto> hardwares,
            ICollection<int> equipmentIds,
            ICollection<LabEquipmentInputDto> equipments,
            ICollection<string> imageUrls,
            ICollection<int> facilityIds,
            ICollection<LabFacilityInputDto> facilities)
        {
            var lab = new Lab
            {
                Id = id,
                Name = name,
                Description = description,
                Floor = floor,
                Capacity = capacity,
                BuildingId = buildingId,
                CategoryId = categoryId
            };

            lab.Devices = Enumerable.Range(1, devicesCount)
                .Select(index => new Device
                {
                    Name = $"PC-{index:D2}-{name}",
                    Note = string.Empty,
                    Status = DeviceStatus.Available
                })
                .ToList();

            lab.LabSoftwares = [
                ..softwareIds
                    .Distinct()
                    .Select(softwareId => new LabSoftware
                    {
                        SoftwareId = softwareId
                    }),
                ..softwares
                    .Where(software => !string.IsNullOrWhiteSpace(software.Name))
                    .Select(software => new LabSoftware
                    {
                        Software = new Software
                        {
                            Name = software.Name
                        }
                    })
            ];

            lab.LabHardwares = [
                ..hardwareIds
                    .Distinct()
                    .Select(hardwareId => new LabHardware
                    {
                        HardwareId = hardwareId
                    }),
                ..hardwares
                    .Where(hardware => !string.IsNullOrWhiteSpace(hardware.Name))
                    .Select(hardware => new LabHardware
                    {
                        Hardware = new Hardware
                        {
                            Name = hardware.Name,
                            Count = hardware.Count,
                            Status = hardware.Status
                        }
                    })
            ];

            lab.LabEquipments = [
                ..equipmentIds
                    .Distinct()
                    .Select(equipmentId => new LabEquipment
                    {
                        EquipmentId = equipmentId
                    }),
                ..equipments
                    .Where(equipment => !string.IsNullOrWhiteSpace(equipment.Name))
                    .Select(equipment => new LabEquipment
                    {
                        Equipment = new Equipment
                        {
                            Name = equipment.Name
                        }
                    })
            ];

            lab.Images = imageUrls
                .Select(imageUrl => new Image
                {
                    ImgUrl = imageUrl
                })
                .ToList();

            lab.LabFacilities = [
                ..facilityIds
                    .Distinct()
                    .Select(facilityId => new LabFacility
                    {
                        FacilityId = facilityId
                    }),
                ..facilities
                    .Where(facility => !string.IsNullOrWhiteSpace(facility.Name))
                    .Select(facility => new LabFacility
                    {
                        Facility = new Facility
                        {
                            Name = facility.Name
                        }
                    })
            ];

            return lab;
        }

        private static LabDto MapToDto(Lab entity)
        {
            return new LabDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Floor = entity.Floor,
                Capacity = entity.Capacity,
                BuildingId = entity.BuildingId,
                BuildingName = entity.Building.Name,
                CategoryId = entity.CategoryId,
                CategoryName = entity.Category.Name,
                DevicesCount = entity.Devices.Count,
                Devices = entity.Devices
                    .Select(device => new DeviceDto
                    {
                        Id = device.Id,
                        Name = device.Name,
                        Note = device.Note,
                        Status = device.Status,
                        LabId = device.LabId
                    })
                    .ToList(),
                Softwares = entity.LabSoftwares
                    .Select(labSoftware => new SoftwareDto
                    {
                        Id = labSoftware.SoftwareId,
                        Name = labSoftware.Software.Name
                    })
                    .ToList(),
                Hardwares = entity.LabHardwares
                    .Select(labHardware => new HardwareDto
                    {
                        Id = labHardware.HardwareId,
                        Name = labHardware.Hardware.Name,
                        Count = labHardware.Hardware.Count,
                        Status = labHardware.Hardware.Status
                    })
                    .ToList(),
                Equipments = entity.LabEquipments
                    .Select(labEquipment => new EquipmentDto
                    {
                        Id = labEquipment.EquipmentId,
                        Name = labEquipment.Equipment.Name
                    })
                    .ToList(),
                Facilities = entity.LabFacilities
                    .Select(labFacility => new FacilityDto
                    {
                        Id = labFacility.FacilityId,
                        Name = labFacility.Facility.Name
                    })
                    .ToList(),
                ImageUrls = entity.Images
                    .Select(image => image.ImgUrl)
                    .ToList()
            };
        }
    }
}