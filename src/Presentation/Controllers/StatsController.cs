using Application.DTOs.Stats;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Provides system dashboard statistics.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController(StoreDbContext dbContext) : ControllerBase
    {
        /// <summary>
        /// Retrieves aggregated platform statistics.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the calculated statistics</response>
        [HttpGet]
        [ProducesResponseType(typeof(StatsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<StatsDto>> Get(CancellationToken cancellationToken)
        {
            var totalBuildings = await dbContext.Buildings.CountAsync(cancellationToken);
            var totalLabs = await dbContext.Labs.CountAsync(cancellationToken);
            var totalCapacity = await dbContext.Labs.SumAsync(l => (int?)l.Capacity, cancellationToken);
            var availableDevices = await dbContext.Devices
                .CountAsync(d => d.Status == DeviceStatus.Available, cancellationToken);
            var totalSoftwares = await dbContext.Softwares.CountAsync(cancellationToken);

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
                AvailableDevices = availableDevices,
                TotalSoftwares = totalSoftwares,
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
