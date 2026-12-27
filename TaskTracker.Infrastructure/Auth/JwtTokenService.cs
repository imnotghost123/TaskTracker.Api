using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Infrastructure.Auth;
using IDatabase = StackExchange.Redis.IDatabase;

namespace TaskTracker.Infrastructure.Auth;

public class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly IDistributedCache _cache;
    private readonly IDatabase _redis;

    public JwtTokenService(IOptions<JwtSettings> options, IConnectionMultiplexer redis, IDistributedCache cache)
    {
        _settings = options.Value;
        _redis = redis.GetDatabase();
        _cache = cache;
    }

    private static string RedisKey(string userId) => $"auth:token:{userId}";


    public async Task<TokenResult> GetOrCreateTokenAsync(AuthUser user)
    {
        var key = RedisKey(user.Id).ToString();

        // 1. Reuse the token if it still exists (stored as "ticks|token")
        var existing = await _cache.GetStringAsync(key);
        if (existing is not null)
        {
            var parts = existing.Split('|', 2);
            return new TokenResult(parts[1], new DateTime(long.Parse(parts[0]), DateTimeKind.Utc));
        }

        // 2. Otherwise generate a new one
        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);
        var token = CreateJwt(user, expiresAt);

        // 3. Save it until it expires
        await _cache.SetStringAsync(key, $"{expiresAt.Ticks}|{token}",
            new DistributedCacheEntryOptions { AbsoluteExpiration = new DateTimeOffset(expiresAt) });

        return new TokenResult(token, expiresAt);
    }
    //public async Task<TokenResult> GetOrCreateTokenAsync(AuthUser user)
    //{
    //    var key = RedisKey(user.Id);

    //    // 1. Reuse the token if it still exists
    //    var existing = await _redis.StringGetWithExpiryAsync(key);
    //    if (existing.Value.HasValue && existing.Expiry is { } remaining)
    //        return new TokenResult(existing.Value!, DateTime.UtcNow.Add(remaining));

    //    // 2. Otherwise generate a new one
    //    var lifetime = TimeSpan.FromMinutes(_settings.ExpiryMinutes);
    //    var expiresAt = DateTime.UtcNow.Add(lifetime);
    //    var token = CreateJwt(user, expiresAt);

    //    // 3. Save only if no other request saved one first
    //    if (await _redis.StringSetAsync(key, token, lifetime, When.NotExists))
    //        return new TokenResult(token, expiresAt);

    //    return await GetOrCreateTokenAsync(user);
    //}

    public async Task<bool> IsTokenActiveAsync(string userId, string token)
    {
        var stored = await _redis.StringGetAsync(RedisKey(userId));
        return stored.HasValue && stored == token;
    }

    public Task RevokeTokenAsync(string userId) =>
        _redis.KeyDeleteAsync(RedisKey(userId));

    private string CreateJwt(AuthUser user, DateTime expiresAt)
    {
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}