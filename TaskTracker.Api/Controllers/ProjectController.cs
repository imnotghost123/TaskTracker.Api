using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.Services.Projects.Commands;

namespace TaskTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : MediatRController
    {
        [HttpPost]
        public async Task<IActionResult> CreateProject(
            [FromBody] CreateProjectsCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);

            return Ok(result);
        }

        [Authorize]
        [HttpPut("{projectId:guid}/assign")]
        public async Task<IActionResult> Assign(
Guid projectId, [FromBody] Guid userId, CancellationToken ct)
        {
            var ok = await Mediator.Send(
    new AssignProjectCommand { ProjectId = projectId, UserId = userId }, ct);

            return ok ? NoContent() : NotFound();
        }
    }



}
