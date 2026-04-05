using Application.Shared;
using Domain.Models;
using Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Specifications
{
    public class StudentIssueSpecification : BaseSpecification<StudentIssue, int>
    {
        public StudentIssueSpecification(IssueQueryParams queryParams)
           : base(p => (!queryParams.IssueId.HasValue || p.Id == queryParams.IssueId)
                    && (!queryParams.IssueType.HasValue || p.IssueType == queryParams.IssueType)
           )
        {
            ApplyPagination(queryParams.PageSize, queryParams.PageNumber);
        }
           
           
    }
}
