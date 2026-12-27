using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Application.Common.Interfaces.MessageQueue;
using TaskTracker.Application.Common.Interfaces.Resposibilities;
using TaskTracker.Infrastructure.Auth;
using TaskTracker.Infrastructure.External;


//using TaskTracker.Application.Interfaces;
using TaskTracker.Infrastructure.Persistence;
using TaskTracker.Infrastructure.Repository;
//using TaskTracker.Infrastructure.Repositories;

namespace TaskTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<TaskTrackerDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        //// Repositories
        services.AddScoped<IUserRepo, UserRepository>();
        services.AddScoped<IProjectRepo, ProjectRepository>();
        services.AddScoped<ITaskItemRepo, TaskItemRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        //// Unit of Work
        //services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton(_ =>
       new ServiceBusClient(
           configuration.GetConnectionString("ServiceBus")
       ));
        services.AddSingleton<IMessagePublisher, ServiceBusPublisher>();
        services.AddSingleton<IEmailService, SmtpEmailService>();
        services.AddHostedService<ProjectAssignedConsumer>();


        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));

        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordService, PasswordService>();

        services.AddDistributedMemoryCache();
        return services;
    }
}

