using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using IsconApi.Application;
using IsconApi.Infrastructure;
using IsconApi.Infrastructure.Persistence;
using IsconApi.WebApi.Middlewares;
using IsconApi.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "ISCON Yatra API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register Clean Architecture Layer services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// ── Verify DB connection on startup (gives clear error instead of transient failure) ──
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<IsconDbContext>();
        var canConnect = await db.Database.CanConnectAsync();
        if (canConnect)
            logger.LogInformation("✅ PostgreSQL connection successful.");
        else
            logger.LogError("❌ PostgreSQL connection FAILED. Check appsettings.json connection string.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ DB startup check failed: {Message}", ex.Message);
    }
}

app.UseCors("AllowAll");
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ISCON Yatra API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
