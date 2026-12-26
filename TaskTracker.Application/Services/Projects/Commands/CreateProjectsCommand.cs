using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos;
using TaskTracker.Application.Common.Dtos.Request;
using TaskTracker.Application.Common.Dtos.Responses;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Domain;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Services.Projects.Commands
{
    // return projectdto
    public class CreateProjectsCommand :IRequest<ProjectDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public List<CreateTaskItemRequest> Tasks { get; set; } = new();
    }

    public class CreateProjectsCommandHandler
      : IRequestHandler<CreateProjectsCommand, ProjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateProjectsCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProjectDto> Handle(
            CreateProjectsCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Convert request tasks into Domain input models
            var tasks = request.Tasks.Select(task =>
                new TaskItemInput(
                    task.Title,
                    task.Description,
                    task.Priority
                )).ToList();

            // 2. Create Project aggregate with TaskItems
            var project = Project.Create(
                request.Name,
                request.Description,
                tasks
            );

            // 3. Add Project aggregate
            await _unitOfWork.project.AddAsync(project);

            // 4. Save Project and its TaskItems
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Map Project Entity to DTO
            var result = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt,

                TasksItem = project.Tasks.Select(task => new TaskItemDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Priority = task.Priority
                }).ToList()
            };

            return result;
        }
    }
}
