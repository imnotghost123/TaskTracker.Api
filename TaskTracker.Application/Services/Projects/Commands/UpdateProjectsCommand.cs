using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Services.Projects.Commands
{
    public class UpdateProjectsCommand :IRequest<Unit>
    {
    }

    public class UpdateProjectsCommandHandler
      : IRequestHandler<UpdateProjectsCommand, Unit>
    {
        public UpdateProjectsCommandHandler()
        {
        }
        public async Task<Unit> Handle(
            UpdateProjectsCommand request,
            CancellationToken cancellationToken)
        {
            // Implement the logic to update a project here
            return Unit.Value;
        }
    }
}
