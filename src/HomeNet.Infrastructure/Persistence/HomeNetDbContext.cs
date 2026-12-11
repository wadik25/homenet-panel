using System.Net.NetworkInformation;
using HomeNet.Domain.Alerts;
using HomeNet.Domain.Devices;
using HomeNet.Domain.People;
using HomeNet.Domain.Usage;
using Microsoft.EntityFrameworkCore;

namespace HomeNet.Infrastructure.Persistence;

public sealed class HomeNetDbContext(DbContextOptions<HomeNetDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();

    public DbSet<Person> People => Set<Person>();

    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<CounterSnapshot> CounterSnapshots => Set<CounterSnapshot>();

    public DbSet<UsageHour> UsageHours => Set<UsageHour>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<Device>(device =>
        {
            device.HasKey(d => d.Id);
            // Stored as PostgreSQL's native macaddr type.
            device.Property(d => d.Mac)
                .HasConversion(mac => new PhysicalAddress(mac.ToByteArray()), value => MacAddress.FromBytes(value.GetAddressBytes()))
                .HasColumnType("macaddr");
            device.HasIndex(d => d.Mac).IsUnique();
            // IPAddress maps to PostgreSQL's inet type.
            device.Property(d => d.LastIpAddress);
            device.Property(d => d.ReportedName).HasMaxLength(200);
            device.Property(d => d.CustomName).HasMaxLength(Device.MaxNameLength);
            device.Property(d => d.Connection).HasConversion<string>().HasMaxLength(20);
            device.HasOne(d => d.Person).WithMany(p => p.Devices).HasForeignKey(d => d.PersonId).OnDelete(DeleteBehavior.SetNull);
            device.Ignore(d => d.DisplayName);
            device.Ignore(d => d.HasPrivateMac);
        });

        modelBuilder.Entity<Person>(person =>
        {
            person.HasKey(p => p.Id);
            person.Property(p => p.Name).HasMaxLength(Person.MaxNameLength);
            person.HasIndex(p => p.Name).IsUnique();
            person.Navigation(p => p.Devices).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Alert>(alert =>
        {
            alert.HasKey(a => a.Id);
            alert.Property(a => a.Type).HasConversion<string>().HasMaxLength(40);
            alert.HasOne(a => a.Device).WithMany().HasForeignKey(a => a.DeviceId).OnDelete(DeleteBehavior.Cascade);
            alert.HasIndex(a => a.ResolvedAt);
            alert.Ignore(a => a.IsOpen);
        });

        modelBuilder.Entity<CounterSnapshot>(snapshot =>
        {
            snapshot.HasKey(s => s.DeviceId);
            snapshot.HasOne<Device>().WithOne().HasForeignKey<CounterSnapshot>(s => s.DeviceId).OnDelete(DeleteBehavior.Cascade);
            snapshot.Ignore(s => s.Counters);
        });

        modelBuilder.Entity<UsageHour>(usage =>
        {
            usage.HasKey(u => new { u.DeviceId, u.HourStart });
            usage.HasOne<Device>().WithMany().HasForeignKey(u => u.DeviceId).OnDelete(DeleteBehavior.Cascade);
            usage.HasIndex(u => u.HourStart);
        });
    }
}
