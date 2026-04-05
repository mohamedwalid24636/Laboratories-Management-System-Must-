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
    public class StudentIssueCountSpecification : BaseSpecification<StudentIssue, int>
    {
        public StudentIssueCountSpecification(IssueQueryParams queryParams)
           : base(p => (!queryParams.IssueId.HasValue || p.Id == queryParams.IssueId)
                    && (!queryParams.IssueType.HasValue || p.IssueType == queryParams.IssueType)
           )
        {
           
        }
    }
}
