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

        private IQueryable<Lab> CreateQuery()
        {
            return dbContext.Labs
                .AsNoTracking()
                .AsSplitQuery()
                .Include(lab => lab.Devices)
                .Include(lab => lab.Images)
                .Include(lab => lab.LabFacilities)
                    .ThenInclude(labFacility => labFacility.Facility);
        }
    }
}