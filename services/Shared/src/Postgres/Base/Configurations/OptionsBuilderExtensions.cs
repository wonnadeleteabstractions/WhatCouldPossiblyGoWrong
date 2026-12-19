using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations.Enums;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

/// <summary>
///     Extension methods for configuring options in the Postgres context.
/// </summary>
public static class OptionsBuilderExtensions
{
    /// <summary>
    ///     Configures the naming convention used for the database schema.
    /// </summary>
    public static DbContextOptionsBuilder<TDbContext> UseNamingStyle<TDbContext>(
        this DbContextOptionsBuilder<TDbContext> optionsBuilder,
        DbNamingConvention namingStyle)
        where TDbContext : DbContext
    {
        return namingStyle switch
        {
            DbNamingConvention.Default => optionsBuilder,
            DbNamingConvention.LowerCase => optionsBuilder.UseLowerCaseNamingConvention(),
            DbNamingConvention.UpperCase => optionsBuilder.UseUpperCaseNamingConvention(),
            DbNamingConvention.SnakeCase => optionsBuilder.UseSnakeCaseNamingConvention(),
            DbNamingConvention.UpperSnakeCase => optionsBuilder.UseUpperSnakeCaseNamingConvention(),
            DbNamingConvention.CamelCase => optionsBuilder.UseCamelCaseNamingConvention(),
            _ => throw new NotSupportedException($"The naming style '{namingStyle}' is not supported.")
        };
    }
}