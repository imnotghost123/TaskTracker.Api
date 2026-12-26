using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Services.Projects.Query
{
    public class QueryProjects :IRequest<Unit>
    {
       
    }

    public class QueryProjectsHandler : IRequestHandler<QueryProjects, Unit>
    {
        public async Task<Unit> Handle(
            QueryProjects request,
            CancellationToken cancellationToken)
        {
            // Implement the logic to query projects here
            return Unit.Value;
        }
    }
}
