using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Interfaces
{
    public record AuthUser(string Id, string Email);
    public record TokenResult(string AccessToken, DateTime ExpiresAtUtc);

    public interface ITokenService
    {
        Task<TokenResult> GetOrCreateTokenAsync(AuthUser user);
        Task<bool> IsTokenActiveAsync(string userId, string token);
        Task RevokeTokenAsync(string userId);
    }

    public interface IUserValidator
    {
        Task<AuthUser?> ValidateAsync(string email, string password);
    }

}
