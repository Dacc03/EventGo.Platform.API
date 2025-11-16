using System;
using System.Linq;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class EntityConfigurationExtensions
{
    public static ModelBuilder ApplySharedConventions(this ModelBuilder modelBuilder)
    {
        modelBuilder.ApplySnakeCaseNames();
        modelBuilder.ApplyUtcDateTimeConverters();
        return modelBuilder;
    }

    private static void ApplySnakeCaseNames(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.GetTableName()?.Underscore());

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(property.Name.Underscore());
            }

            foreach (var key in entity.GetKeys())
            {
                key.SetName(key.GetName()?.Underscore());
            }

            foreach (var index in entity.GetIndexes())
            {
                index.SetDatabaseName(index.GetDatabaseName()?.Underscore());
            }
        }
    }

    private static void ApplyUtcDateTimeConverters(this ModelBuilder modelBuilder)
    {
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        foreach (var property in modelBuilder.Model
                     .GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?)))
        {
            property.SetValueConverter(property.ClrType == typeof(DateTime)
                ? dateTimeConverter
                : nullableDateTimeConverter);
        }
    }
}
