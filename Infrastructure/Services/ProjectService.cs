using Application.Dtos.Request.ProjectsRequest;
using Application.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
namespace Infrastructure.Services
{


    public class ProjectService : IProjectService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ProjectService> _logger;

        private const string Endpoint = "api/Project";

        public ProjectService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<ProjectService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        private HttpClient CreateClient()
        {
            return _httpClientFactory.CreateClient("TaskTrackerApi");
        }

        // GET: api/Project
        public async Task<IEnumerable<ProjectDto>> QueryProjectsAsync(
            CancellationToken ct = default)
        {
            try
            {
                var client = CreateClient();

                var result = await client.GetFromJsonAsync<IEnumerable<ProjectDto>>(
                    Endpoint, ct);

                return result ?? Enumerable.Empty<ProjectDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error querying projects.");
                throw;
            }
        }

        // POST: api/Project
        public async Task<JsonElement> CreateProjectAsync(
            CreateProjectsCommand command,
            CancellationToken ct = default)
        {
            try
            {
                var client = CreateClient();

                var response = await client.PostAsJsonAsync(
                    Endpoint, command, ct);

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<JsonElement>(
                    cancellationToken: ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project.");
                throw;
            }
        }

        // PUT: api/Project/{projectId}/assign
        public async Task AssignProjectAsync(
            Guid projectId,
            Guid userId,
            CancellationToken ct = default)
        {
            try
            {
                var client = CreateClient();

                var response = await client.PutAsJsonAsync(
                    $"{Endpoint}/{projectId}/assign",
                    userId,
                    ct);

                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error assigning project {ProjectId} to user {UserId}.",
                    projectId,
                    userId);

                throw;
            }
        }

        // PUT: api/Project/{id}
        public async Task UpdateProjectAsync(
            Guid id,
            UpdateProjectsCommand command,
            CancellationToken ct = default)
        {
            try
            {
                var client = CreateClient();

                var response = await client.PutAsJsonAsync(
                    $"{Endpoint}/{id}",
                    command,
                    ct);

                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating project {ProjectId}.",
                    id);

                throw;
            }
        }

        // DELETE: api/Project/{id}
        public async Task DeleteProjectAsync(
            Guid id,
            CancellationToken ct = default)
        {
            try
            {
                var client = CreateClient();

                var response = await client.DeleteAsync(
                    $"{Endpoint}/{id}",
                    ct);

                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting project {ProjectId}.",
                    id);

                throw;
            }
        }
    }
}
