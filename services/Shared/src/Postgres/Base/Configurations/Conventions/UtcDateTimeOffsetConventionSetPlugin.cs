using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations.Conventions;

/// <summary>
///     Registers <see cref="UtcDateTimeOffsetConvention"/> in the convention set of the context.
/// </summary>
public sealed class UtcDateTimeOffsetConventionSetPlugin : IConventionSetPlugin
{
    /// <inheritdoc />
    public ConventionSet ModifyConventions(ConventionSet conventionSet)
    {
        conventionSet.ModelFinalizingConventions.Add(new UtcDateTimeOffsetConvention());
        return conventionSet;
    }
}