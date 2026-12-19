using MassTransit;
using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="ClinicalDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfiguration(new MedicalCardConfiguration())
            .ApplyConfiguration(new AllergyConfiguration())
            .ApplyConfiguration(new VaccinationConfiguration())
            .ApplyConfiguration(new AccessGrantConfiguration())
            .ApplyConfiguration(new EncounterConfiguration())
            .ApplyConfiguration(new DiagnosisConfiguration())
            .ApplyConfiguration(new ReferralConfiguration());

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}