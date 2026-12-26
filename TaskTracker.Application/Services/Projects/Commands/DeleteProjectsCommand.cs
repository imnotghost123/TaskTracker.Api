using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos.Request;

namespace TaskTracker.Application.Services.Projects.Commands
{
    public class DeleteProjectsCommand : IRequest<Unit>
    {
        
    }

public class DeleteProjectsCommandHandler
      : IRequestHandler<DeleteProjectsCommand, Unit>
    {
        public DeleteProjectsCommandHandler()
        {
        }
        public async Task<Unit> Handle(
            DeleteProjectsCommand request,
            CancellationToken cancellationToken)
        {
            // Implement the logic to delete a project here
            return Unit.Value;
        }
    }
}
