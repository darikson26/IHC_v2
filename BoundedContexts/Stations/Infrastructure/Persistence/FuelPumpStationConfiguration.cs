using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Infrastructure.Persistence;

public sealed class FuelPumpStationConfiguration : IEntityTypeConfiguration<FuelPumpStation>
{
    public void Configure(EntityTypeBuilder<FuelPumpStation> builder)
    {
        builder.ToTable("fuel_pump_stations");
        builder.HasKey(station => station.Id);
        builder.Property(station => station.Id).ValueGeneratedOnAdd();
        builder.Property(station => station.SerialCode).IsRequired().HasMaxLength(24);
        builder.Property(station => station.NozzleStandard).IsRequired().HasMaxLength(20);
        builder.Property(station => station.ActiveDispenseId).IsRequired(false);
        builder.Property(station => station.CreatedAt).IsRequired();
        builder.Property(station => station.UpdatedAt).IsRequired();
        builder.Ignore(station => station.StartDate);
        builder.Ignore(station => station.EndDate);
        builder.Ignore(station => station.AvailabilityState);
        builder.OwnsOne(station => station.CalibrationWindow);
        builder.Navigation(station => station.CalibrationWindow).IsRequired();
    }
}
