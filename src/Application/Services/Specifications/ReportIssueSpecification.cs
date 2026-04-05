using Application.Shared;
using Domain.Enums;
using Domain.Models;
using Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Specifications
{
    public class ReportIssueSpecification : BaseSpecification<Report, int>
    {
        public ReportIssueSpecification(ReportQueryParams queryParams)
            : base( p => (!queryParams.Status.HasValue || p.Status == queryParams.Status)
                    && (!queryParams.Type.HasValue || p.Type == queryParams.Type)
                    && (!queryParams.UserId.HasValue || p.UserId == queryParams.UserId)
                    && (!queryParams.DeviceId.HasValue || p.DeviceId == queryParams.DeviceId)
                    && (!queryParams.LabId.HasValue || p.LabId == queryParams.LabId)
                    && (!queryParams.FromDate.HasValue || p.Date >= queryParams.FromDate)
                    && (!queryParams.ToDate.HasValue || p.Date <= queryParams.ToDate)
            )
        {
            ApplyPagination(queryParams.PageSize, queryParams.PageNumber);
        }
    }
}
