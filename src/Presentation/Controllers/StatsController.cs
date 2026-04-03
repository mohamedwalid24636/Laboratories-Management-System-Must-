using Application.DTOs.Stats;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;

namespace Presentation.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController(StoreDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<StatsDto>> Get(CancellationToken cancellationToken)
        {
            var totalBuildings = await dbContext.Buildings.CountAsync(cancellationToken);
            var totalLabs = await dbContext.Labs.CountAsync(cancellationToken);
            var totalCapacity = await dbContext.Labs.SumAsync(l => (int?)l.Capacity, cancellationToken);

            var pendingRequests = await dbContext.Requests
                .CountAsync(r => r.Status == RequestStatus.Pending, cancellationToken);

            var activeRequests = await dbContext.Requests
                .CountAsync(r => r.Status != RequestStatus.Rejected, cancellationToken);

            var openReports = await dbContext.Reports
                .CountAsync(r => r.Status == ReportStatus.Open, cancellationToken);

            var labsInMaintenance = await dbContext.Reports
                .Where(r => r.Status == ReportStatus.Open)
                .Select(r => r.LabId)
                .Distinct()
                .CountAsync(cancellationToken);

            var result = new StatsDto
            {
                TotalBuildings = totalBuildings,
                TotalLabs = totalLabs,
                TotalCapacity = totalCapacity ?? 0,
                ActiveRequests = activeRequests,
                PendingRequests = pendingRequests,
                OpenReports = openReports,
                LabsInMaintenance = labsInMaintenance,
                AvailableLabs = Math.Max(totalLabs - labsInMaintenance, 0)
            };

            return Ok(result);
        }
    }
}
