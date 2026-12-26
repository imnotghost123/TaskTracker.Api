using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Projects.Commands
{
    public class UpdateProjectsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateProjectsCommandHandler : IRequestHandler<UpdateProjectsCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateProjectsCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<bool> Handle(UpdateProjectsCommand request, CancellationToken ct)
        {
            // 1. Find the project
            var project = await _unitOfWork.project.GetByIdAsync(request.Id, ct);
            if (project is null) return false;

            // 2. Update and save
            project.UpdateDetails(request.Name, request.Description);
            _unitOfWork.project.Update(project);
            await _unitOfWork.SaveChangesAsync(ct);
            return true;
        }
    }
}
