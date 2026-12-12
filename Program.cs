using System.Globalization;
using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Application.ACL;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Infrastructure.ACL;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Infrastructure.Persistence;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Infrastructure.Persistence;
using Repsol.ServiceStations.u202422620.Shared.Application;
using Repsol.ServiceStations.u202422620.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Json;
using Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Middleware;
using Repsol.ServiceStations.u202422620.Shared.Interfaces.REST.Resources;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new StrictDateTimeJsonConverter()));
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Repsol Service Stations API",
            Version = "v1",
            Description = "API for listing fuel pump stations and recording fuel dispense events."
        };

        return Task.CompletedTask;
    });
    options.AddOperationTransformer((operation, context, _) =>
    {
        var route = context.Description.RelativePath?.TrimStart('/');
        var method = context.Description.HttpMethod;

        if (method == "POST" && route == "api/v1/fuel-dispenser-events")
        {
            operation.Summary = "Start a fuel dispense event";
            operation.Description = "Records one dispense event, calculates the total amount, and marks the station as occupied within a transaction.";
        }
        else if (method == "GET" && route == "api/v1/fuel-pump-stations")
        {
            operation.Summary = "List fuel pump stations";
            operation.Description = "Returns all stored fuel pump stations with their current calculated calibration availability.";
        }

        return Task.CompletedTask;
    });
});
builder.Services.AddCortexMediator(new[] { typeof(Program).Assembly }, options => options.AddDefaultBehaviors());
builder.Services.AddScoped<AuditSaveChangesInterceptor>();
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("RepsolDatabase")
        ?? throw new InvalidOperationException("Connection string RepsolDatabase is missing.");

    options
        .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)))
        .UseSnakeCaseNamingConvention()
        .AddInterceptors(serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>())
        .UseSeeding(FuelPumpStationSeeder.Seed)
        .UseAsyncSeeding(FuelPumpStationSeeder.SeedAsync);
});
builder.Services.AddScoped<IFuelPumpStationRepository, FuelPumpStationRepository>();
builder.Services.AddScoped<IFuelDispenseEventRepository, FuelDispenseEventRepository>();
builder.Services.AddScoped<IPumpStationContextFacade, PumpStationContextFacade>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = new[]
    {
        new CultureInfo("en"),
        new CultureInfo("es-ES"),
        new CultureInfo("es-PE")
    };

    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders.Insert(0, new AcceptLanguageHeaderRequestCultureProvider());
});
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        var cultureName = CultureInfo.CurrentUICulture.Name;
        var message = ApiMessageCatalog.GetMessage("ValidationFailed", cultureName);

        return new BadRequestObjectResult(new ApiErrorResource(400, message, errors));
    };
});

var app = builder.Build();

app.UseRequestLocalization();
app.UseMiddleware<ExceptionMiddleware>();
app.MapOpenApi();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await database.Database.EnsureCreatedAsync();
}

app.Run();

public partial class Program { }
