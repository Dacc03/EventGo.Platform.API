using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class EntityConfigurationExtensions
{
    public static void ConfigureEntity<T>(this EntityTypeBuilder<T> builder)
        where T : class
    {
        builder.Property<Guid>("Id").IsRequired();
        builder.HasKey("Id");
    }
}