using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos.Request;
using TaskTracker.Application.Common.Dtos.Responses;
using TaskTracker.Application.Common.Interfaces;

namespace TaskTracker.Application.Services.Projects.Query
{
    public record QueryProjects : IRequest<List<ProjectDto>>;
    public class QueryProjectsHandler : IRequestHandler<QueryProjects, List<ProjectDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public QueryProjectsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<List<ProjectDto>> Handle(QueryProjects request, CancellationToken ct)
        {
            var projects = await _unitOfWork.project.GetAllAsync(ct);
            return projects
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    TasksItem = new List<TaskItemDto>()
                })
                .ToList();
        }
    }
}
