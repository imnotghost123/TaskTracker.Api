using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Application.Common.Interfaces.MessageQueue;

namespace TaskTracker.Application.Services.Projects.Commands
{
    public class AssignProjectCommand : IRequest<bool>
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
    }

    public class AssignProjectCommandHandler : IRequestHandler<AssignProjectCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessagePublisher _publisher;

        public AssignProjectCommandHandler(IUnitOfWork unitOfWork, IMessagePublisher publisher)
        {
            _unitOfWork = unitOfWork;
            _publisher = publisher;
        }

        public async Task<bool> Handle(
            AssignProjectCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Find the project and user
            var project = await _unitOfWork.project.GetByIdAsync(request.ProjectId);
            var user = await _unitOfWork.users.GetByIdAsync(request.UserId, cancellationToken);
            if (project is null || user is null)
                return false;

            // 2. Assign (the domain records the event) and save
            project.AssignTo(user.Id);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 3. Publish each event to the queue
            foreach (var e in project.Events)
            {
                await _publisher.PublishAsync(
                    new ProjectAssignedMessage(e.ProjectId, e.ProjectName, user.Username, user.Email),
                    cancellationToken);
            }

            project.ClearEvents();
            return true;
        }
    }
}
