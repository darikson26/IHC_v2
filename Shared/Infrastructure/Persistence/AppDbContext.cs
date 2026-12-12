using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.Shared.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<FuelPumpStation> FuelPumpStations => Set<FuelPumpStation>();
    public DbSet<FuelDispenseEvent> FuelDispenseEvents => Set<FuelDispenseEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
