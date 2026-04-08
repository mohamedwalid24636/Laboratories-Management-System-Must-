using Application.Interfaces.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;

namespace Persistence.Repositories
{
    public class LabReadRepository(StoreDbContext dbContext) : ILabReadRepository
    {
        public async Task<IEnumerable<Lab>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await CreateQuery()
                .ToListAsync(cancellationToken);
        }

        public async Task<Lab?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await CreateQuery()
                .FirstOrDefaultAsync(lab => lab.Id == id, cancellationToken);
        }

        public async Task<Lab?> GetByIdForDeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Labs
                .AsSplitQuery()
                .Include(lab => lab.Devices)
                .Include(lab => lab.LabSoftwares)
                .Include(lab => lab.LabHardwares)
                .Include(lab => lab.LabEquipments)
                .Include(lab => lab.Images)
                .Include(lab => lab.LabFacilities)
                .Include(lab => lab.Requests)
                .FirstOrDefaultAsync(lab => lab.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Lab>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await CreateQuery()
                .Where(lab => lab.CategoryId == categoryId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Lab>> GetByBuildingIdAsync(int buildingId, CancellationToken cancellationToken = default)
        {
            return await CreateQuery()
                .Where(lab => lab.BuildingId == buildingId)
                .ToListAsync(cancellationToken);
        }

        private IQueryable<Lab> CreateQuery()
        {
            return dbContext.Labs
                .AsNoTracking()
                .AsSplitQuery()
                .Include(lab => lab.LabSoftwares)
                    .ThenInclude(labSoftware => labSoftware.Software)
                .Include(lab => lab.LabHardwares)
                    .ThenInclude(labHardware => labHardware.Hardware)
                .Include(lab => lab.LabEquipments)
                    .ThenInclude(labEquipment => labEquipment.Equipment)
                .Include(lab => lab.Devices)
                .Include(lab => lab.Building)
                .Include(lab => lab.Category)
                .Include(lab => lab.Images)
                .Include(lab => lab.LabFacilities)
                    .ThenInclude(labFacility => labFacility.Facility);
        }
    }
}