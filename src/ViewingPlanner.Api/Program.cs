using Microsoft.EntityFrameworkCore;
using Serilog;
using ViewingPlanner.Data;
using ViewingPlanner.Data.Extensions;
using ViewingPlanner.Domain.Entities;
using ViewingPlanner.Common.DTOs;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting ViewingPlanner API");

    var builder = WebApplication.CreateBuilder(args);


    builder.Host.UseSerilog();


    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddViewingPlannerData(builder.Configuration);


    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    var app = builder.Build();


    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseCors("AllowAll");
    }

    app.UseHttpsRedirection();
    app.UseSerilogRequestLogging();
    await app.Services.EnsureDatabaseCreatedAsync();


    app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow })
       .WithName("Health")
       .WithTags("Health");


    app.MapGet("/api/properties", async (ViewingPlannerDbContext context) =>
    {
        var properties = await context.Properties
            .Select(p => new PropertyDto(p.Id, p.Title, p.Address, p.AgentName, p.Notes, p.CreatedAt))
            .ToListAsync();

        return Results.Ok(properties);
    })
    .WithName("GetProperties")
    .WithTags("Properties");


    app.MapGet("/public/{slug}", async (string slug, ViewingPlannerDbContext context) =>
    {
        var viewing = await context.Viewings
            .Include(v => v.Property)
            .Include(v => v.Attendees)
            .FirstOrDefaultAsync(v => v.PublicSlug == slug);

        if (viewing == null)
            return Results.NotFound();

        var dto = new PublicViewingDto(
            $"{viewing.Property.Title} - Viewing",
            viewing.Property.Address,
            viewing.StartUtc,
            viewing.Capacity,
            viewing.RemainingCapacity,
            viewing.IsFull
        );

        return Results.Ok(dto);
    })
    .WithName("GetPublicViewing")
    .WithTags("Public");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}