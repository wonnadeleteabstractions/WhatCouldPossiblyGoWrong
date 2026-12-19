using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;

/// <summary>
///     Represents a diagnosis established during an encounter.
/// </summary>
public sealed class Diagnosis
{
    /// <summary>Unique identifier of the diagnosis.</summary>
    public DiagnosisId Id { get; }

    /// <summary>ICD-10 code of the diagnosis.</summary>
    public Icd10Code Icd10Code { get; }

    /// <summary>Human-readable name of the diagnosis.</summary>
    public DiagnosisName Name { get; }

    /// <summary>Indicates whether this is the main diagnosis of the encounter.</summary>
    public bool IsPrimary { get; private set; }

    /// <summary>Verification status of the diagnosis.</summary>
    public DiagnosisCertainty Certainty { get; private set; }

    /// <summary>Date and time when the diagnosis was established (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Indicates whether the diagnosis was ruled out.</summary>
    public bool IsRefuted => Certainty is DiagnosisCertainty.Refuted;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Diagnosis()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Diagnosis(
        DiagnosisId id,
        Icd10Code icd10Code,
        DiagnosisName name,
        DiagnosisCertainty certainty,
        UtcTimestamp createdAt)
    {
        if (certainty is not (DiagnosisCertainty.Provisional or DiagnosisCertainty.Confirmed))
        {
            throw new ClinicalException("A new diagnosis must be either provisional or confirmed.");
        }

        Id = id;
        Icd10Code = icd10Code;
        Name = name;
        Certainty = certainty;
        CreatedAt = createdAt;
        IsPrimary = false;
    }

    /// <summary>
    ///     Creates a new non-primary diagnosis.
    /// </summary>
    internal static Diagnosis Create(
        DiagnosisId id,
        Icd10Code icd10Code,
        DiagnosisName name,
        DiagnosisCertainty certainty,
        UtcTimestamp createdAt) =>
        new(id, icd10Code, name, certainty, createdAt);

    /// <summary>
    ///     Confirms a provisional diagnosis.
    /// </summary>
    internal void Confirm()
    {
        if (IsRefuted)
        {
            throw new ClinicalException("A refuted diagnosis cannot be confirmed.");
        }

        Certainty = DiagnosisCertainty.Confirmed;
    }

    /// <summary>
    ///     Rules the diagnosis out. A refuted diagnosis can no longer be primary.
    /// </summary>
    internal void Refute()
    {
        Certainty = DiagnosisCertainty.Refuted;
        IsPrimary = false;
    }

    /// <summary>
    ///     Makes this diagnosis the main diagnosis of the encounter.
    /// </summary>
    internal void MarkAsPrimary()
    {
        if (IsRefuted)
        {
            throw new ClinicalException("A refuted diagnosis cannot be the primary diagnosis.");
        }

        IsPrimary = true;
    }

    /// <summary>
    ///     Demotes this diagnosis to a secondary one.
    /// </summary>
    internal void UnmarkAsPrimary() => IsPrimary = false;
}