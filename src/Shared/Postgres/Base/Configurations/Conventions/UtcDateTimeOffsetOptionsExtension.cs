using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations.Conventions;

/// <summary>
///     Adds <see cref="UtcDateTimeOffsetConvention"/> to every context,
///     so contexts do not have to repeat it in <c>ConfigureConventions</c>.
/// </summary>
public sealed class UtcDateTimeOffsetOptionsExtension : IDbContextOptionsExtension
{
    public DbContextOptionsExtensionInfo Info => field ??= new ExtensionInfo(this);

    /// <inheritdoc />
    public void ApplyServices(IServiceCollection services) =>
        new EntityFrameworkServicesBuilder(services)
            .TryAdd<IConventionSetPlugin, UtcDateTimeOffsetConventionSetPlugin>();

    /// <inheritdoc />
    public void Validate(IDbContextOptions options)
    {
    }

    private sealed class ExtensionInfo(
        IDbContextOptionsExtension optionsExtension) 
        : DbContextOptionsExtensionInfo(optionsExtension)
    {
        /// <inheritdoc />
        public override bool IsDatabaseProvider => false;

        /// <inheritdoc />
        public override string LogFragment => "UtcDateTimeOffset ";

        /// <inheritdoc />
        public override int GetServiceProviderHashCode() => 0;

        /// <inheritdoc />
        public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other) =>
            other is ExtensionInfo;

        /// <inheritdoc />
        public override void PopulateDebugInfo(IDictionary<string, string> debugInfo) =>
            debugInfo["WhatCouldPossiblyGoWrong:UtcDateTimeOffset"] = "1";
    }
}