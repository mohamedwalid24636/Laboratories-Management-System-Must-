using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Shared
{
    public class ReportQueryParams
    {


        public ReportStatus? Status { get; set; }
        public ReportType? Type { get; set; }
        public int? UserId { get; set; }
        public int? DeviceId { get; set; }
        public int? LabId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }


        #region Pagination

        private const int MaxPagSize = 10;
        private const int DefaultPageSize = 5;
        private int pageSize = DefaultPageSize;
        public int PageNumber { get; set; } = 1;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxPagSize ? MaxPagSize : value; }
        }

        #endregion

    }
}
