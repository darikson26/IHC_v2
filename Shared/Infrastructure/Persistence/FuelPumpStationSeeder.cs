using Microsoft.EntityFrameworkCore;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.Shared.Infrastructure.Persistence;

public static class FuelPumpStationSeeder
{
    private static readonly (int Id, string SerialCode, string NozzleStandard, string StartDate, string EndDate)[] Stations =
    [
        (1, "RP-LIMA-0101", "Euro5-Diesel-HV", "2026-01-01", "2027-12-31"),
        (2, "RP-LIMA-0102", "Regular-90-Std", "2026-01-01", "2028-06-15"),
        (3, "RP-LIMA-0103", "Premium-97-Max", "2026-02-01", "2027-02-01"),
        (4, "RP-LIMA-0104", "GLP-Autogas-Pro", "2026-03-15", "2029-03-15"),
        (5, "RP-LIMA-0105", "GNV-FastFill-V2", "2026-05-10", "2030-05-10")
    ];

    public static void Seed(DbContext context, bool _)
    {
        SeedStations(context);
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, bool _, CancellationToken cancellationToken)
    {
        SeedStations(context);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void SeedStations(DbContext context)
    {
        if (context.Set<FuelPumpStation>().Any())
        {
            return;
        }

        foreach (var station in Stations)
        {
            context.Set<FuelPumpStation>().Add(FuelPumpStation.Create(
                station.Id,
                station.SerialCode,
                station.NozzleStandard,
                DateOnly.Parse(station.StartDate),
                DateOnly.Parse(station.EndDate)));
        }
    }
}
