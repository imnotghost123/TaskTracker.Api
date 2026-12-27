//using Microsoft.EntityFrameworkCore;
//using TaskTracker.Infrastructure.Persistence;
//using TaskTracker.Application;
//using TaskTracker.Infrastructure;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
//builder.Services.AddSwaggerGen();
//// Register Application dependencies
//builder.Services.AddApplication();
//// Register Infrastructure dependencies
//builder.Services.AddInfrastructure(builder.Configuration);

////builder.Services.AddDbContext<TaskTrackerDbContext>(options =>
////    options.UseSqlServer(
////        builder.Configuration.GetConnectionString("DefaultConnection")));

//var app = builder.Build();


//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//    app.UseSwagger();
//    app.UseSwaggerUI();

//    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "V1 tracker");
//    });
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.UseSwagger();
//app.UseSwaggerUI();
//app.Run();


using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Cryptography;
using System.Text;
using TaskTracker.Application;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token only, without the word 'Bearer'"
    });

    //options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    //{
    //    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    //});
});
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing.");
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.MapInboundClaims = false; // keep "sub" and "name" as they are

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        TokenDecryptionKey = new SymmetricSecurityKey(SHA256.HashData(keyBytes)),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        // read the token from the cookie
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["access_token"];
            return Task.CompletedTask;
        },

        // the token must also exist in Redis
        //OnTokenValidated = async context =>
        //{
        //    var service = context.HttpContext.RequestServices
        //        .GetRequiredService<ITokenService>();
        //    var userId = context.Principal?.FindFirst("sub")?.Value;
        //    var token = context.Request.Cookies["access_token"];

        //    if (userId is null || token is null ||
        //        !await service.IsTokenActiveAsync(userId, token))
        //    {
        //        context.Fail("Token expired or revoked.");
        //    }
        //}
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();


