using System.Globalization;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Formats values printed in reports.
/// </summary>
public static class ReportFormat
{
    /// <summary>
    ///     Formats a point in time, e.g. "2026-12-19 21:40 UTC".
    /// </summary>
    public static string DateTime(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);

    /// <summary>
    ///     Formats a point in time for narrow cells, e.g. "2026-12-19 21:40" (UTC).
    /// </summary>
    public static string ShortDateTime(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>
    ///     Formats a calendar date, e.g. "2026-12-19".
    /// </summary>
    public static string Date(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    ///     Formats a record number.
    /// </summary>
    public static string Number(Guid value) => value.ToString().ToUpperInvariant();

    /// <summary>
    ///     Formats a blood type sent by ClinicalService (e.g. "APositive") as "A (II) Rh+".
    /// </summary>
    public static string BloodType(string value) => value switch
    {
        "OPositive" => "0 (I) Rh+",
        "ONegative" => "0 (I) Rh-",
        "APositive" => "A (II) Rh+",
        "ANegative" => "A (II) Rh-",
        "BPositive" => "B (III) Rh+",
        "BNegative" => "B (III) Rh-",
        "ABPositive" => "AB (IV) Rh+",
        "ABNegative" => "AB (IV) Rh-",
        _ => value
    };

    /// <summary>
    ///     Formats a status name, splitting it into words, e.g. "InProgress" as "In progress".
    /// </summary>
    public static string Status(string name)
    {
        var words = new System.Text.StringBuilder(name.Length + 4);

        for (var i = 0; i < name.Length; i++)
        {
            var character = name[i];

            if (i > 0 && char.IsUpper(character))
            {
                words.Append(' ').Append(char.ToLowerInvariant(character));
            }
            else
            {
                words.Append(character);
            }
        }

        return words.ToString();
    }
}