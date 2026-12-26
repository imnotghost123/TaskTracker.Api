using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.Services.Projects.Commands;
using TaskTracker.Application.Services.Projects.Query;

namespace TaskTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectController : MediatRController
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> QueryProjects(CancellationToken ct)
        {
            var result = await Mediator.Send(new QueryProjects(), ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(
            [FromBody] CreateProjectsCommand command, CancellationToken ct)
        {
            var result = await Mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPut("{projectId:guid}/assign")]
        public async Task<IActionResult> Assign(
            Guid projectId, [FromBody] Guid userId, CancellationToken ct)
        {
            var ok = await Mediator.Send(
                new AssignProjectCommand { ProjectId = projectId, UserId = userId }, ct);

            return ok ? NoContent() : NotFound();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProject(
            Guid id, [FromBody] UpdateProjectsCommand command, CancellationToken ct)
        {
            command.Id = id;
            var ok = await Mediator.Send(command, ct);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProject(Guid id, CancellationToken ct)
        {
            var ok = await Mediator.Send(new DeleteProjectsCommand { Id = id }, ct);

            return ok ? NoContent() : NotFound();
        }
    }

}
