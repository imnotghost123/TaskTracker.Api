using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;
using Application.Interface;
using Application.Dtos.Response.AuthResponse;
using Application.Dtos.Request.AuthRequest;
namespace Infrastructure.Services
{


    public class AuthService : IAuthService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthService> _logger;

        private const string Endpoint = "api/auth";

        public AuthService(
            IHttpClientFactory httpClientFactory,
            ILogger<AuthService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        // POST: api/auth/login
        public async Task<LoginResponse?> LoginAsync(
            LoginCommand command,
            CancellationToken ct = default)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("TaskTrackerApi");

                var response = await client.PostAsJsonAsync(
                    $"{Endpoint}/login",
                    command,
                    ct);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    _logger.LogWarning("Authentication failed.");
                    return null;
                }

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>(
                    cancellationToken: ct);

                if (string.IsNullOrWhiteSpace(result?.AccessToken))
                {
                    _logger.LogWarning(
                        "Login response did not contain an access token.");

                    return null;
                }

                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error during authentication.");
                throw;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unexpected error during authentication.");
                throw;
            }
        }
    }
}
