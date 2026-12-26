using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Infrastructure.Auth;

namespace TaskTracker.Api.Common
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddApiAuthentication(
            this IServiceCollection services, IConfiguration configuration)
        {
            var jwt = configuration.GetSection("Jwt").Get<JwtSettings>()!;

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwt.Issuer,
                        ValidAudience = jwt.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero // expire at exactly 60 minutes
                    };

                    options.Events = new JwtBearerEvents
                    {
                        // Runs on every request: the token must also exist in Redis
                        OnTokenValidated = async context =>
                        {
                            var service = context.HttpContext.RequestServices
                                .GetRequiredService<ITokenService>();
                            var userId = context.Principal?.FindFirst("sub")?.Value;
                            var token = (context.SecurityToken as JsonWebToken)?.EncodedToken;

                            if (userId is null || token is null ||
                                !await service.IsTokenActiveAsync(userId, token))
                            {
                                context.Fail("Token expired or revoked.");
                            }
                        }
                    };
                });

            return services;
        }
    }
}
