namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;

/// <summary>
///     ABO/Rh blood type.
/// </summary>
public enum BloodType
{
    /// <summary>O Rh+ (0+).</summary>
    OPositive,

    /// <summary>O Rh- (0-).</summary>
    ONegative,

    /// <summary>A Rh+.</summary>
    APositive,

    /// <summary>A Rh-.</summary>
    ANegative,

    /// <summary>B Rh+.</summary>
    BPositive,

    /// <summary>B Rh-.</summary>
    BNegative,

    /// <summary>AB Rh+.</summary>
    ABPositive,

    /// <summary>AB Rh-.</summary>
    ABNegative
}