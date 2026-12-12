using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202422620.BoundedContexts.Stations.Domain.Model.Aggregates;

namespace Repsol.ServiceStations.u202422620.BoundedContexts.Dispensing.Infrastructure.Persistence;

public sealed class FuelDispenseEventConfiguration : IEntityTypeConfiguration<FuelDispenseEvent>
{
    public void Configure(EntityTypeBuilder<FuelDispenseEvent> builder)
    {
        builder.ToTable("fuel_dispense_events");
        builder.HasKey(dispenseEvent => dispenseEvent.Id);
        builder.Property(dispenseEvent => dispenseEvent.Id).ValueGeneratedOnAdd();
        builder.Property(dispenseEvent => dispenseEvent.DispenseId).IsRequired();
        builder.HasIndex(dispenseEvent => dispenseEvent.DispenseId).IsUnique();
        builder.Property(dispenseEvent => dispenseEvent.PumpStationId).IsRequired();
        builder.Property(dispenseEvent => dispenseEvent.VolumeLiters).HasPrecision(12, 3).IsRequired();
        builder.Property(dispenseEvent => dispenseEvent.UnitPricePerLiter).HasPrecision(12, 4).IsRequired();
        builder.Property(dispenseEvent => dispenseEvent.AttendantCode).IsRequired().HasMaxLength(16);
        builder.Property(dispenseEvent => dispenseEvent.DispenseStatus)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(dispenseEvent => dispenseEvent.StartedAt).IsRequired();
        builder.Property(dispenseEvent => dispenseEvent.CreatedAt).IsRequired();
        builder.Property(dispenseEvent => dispenseEvent.UpdatedAt).IsRequired();
        builder.HasOne<FuelPumpStation>()
            .WithMany()
            .HasForeignKey(dispenseEvent => dispenseEvent.PumpStationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
