using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos.Request;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Projects.Commands
{
    public class DeleteProjectsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }


    public class DeleteProjectsCommandHandler : IRequestHandler<DeleteProjectsCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteProjectsCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<bool> Handle(DeleteProjectsCommand request, CancellationToken ct)
        {
            // 1. Find the project
            var project = await _unitOfWork.project.GetByIdAsync(request.Id, ct);
            if (project is null) return false;

            // 2. Delete and save
            _unitOfWork.project.Delete(project);
            await _unitOfWork.SaveChangesAsync(ct);
            return true;
        }
    }
}
