namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

/// <summary>
///     Input limits checked before the domain normalizes values.
/// </summary>
public static class RegistryLimits
{
    /// <summary>Phone numbers may include spaces, dashes and brackets before normalization.</summary>
    public const int MaxRawPhoneNumberLength = 32;

    /// <summary>Largest page a list query may return.</summary>
    public const int MaxPageSize = 100;
}