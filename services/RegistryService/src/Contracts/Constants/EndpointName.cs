namespace WhatCouldPossiblyGoWrong.RegistryService.Contracts.Constants;

/// <summary>
///     Defines registry API endpoint names.
/// </summary>
public static class EndpointName
{
    public const string RegisterFacility = nameof(RegisterFacility);
    public const string RenameFacility = nameof(RenameFacility);
    public const string RelocateFacility = nameof(RelocateFacility);
    public const string ChangeFacilityContacts = nameof(ChangeFacilityContacts);
    public const string RenewFacilityLicense = nameof(RenewFacilityLicense);
    public const string SuspendFacility = nameof(SuspendFacility);
    public const string ResumeFacility = nameof(ResumeFacility);
    public const string CloseFacility = nameof(CloseFacility);
    public const string RegisterPractitioner = nameof(RegisterPractitioner);
    public const string RenamePractitioner = nameof(RenamePractitioner);
    public const string RenewPractitionerLicense = nameof(RenewPractitionerLicense);
    public const string AddSpeciality = nameof(AddSpeciality);
    public const string RemoveSpeciality = nameof(RemoveSpeciality);
    public const string DeactivatePractitioner = nameof(DeactivatePractitioner);
    public const string ActivatePractitioner = nameof(ActivatePractitioner);
    public const string EmployPractitioner = nameof(EmployPractitioner);
    public const string ChangeJobTitle = nameof(ChangeJobTitle);
    public const string EndEmployment = nameof(EndEmployment);
    public const string GetFacility = nameof(GetFacility);
    public const string GetFacilities = nameof(GetFacilities);
    public const string GetFacilityPractitioners = nameof(GetFacilityPractitioners);
    public const string GetPractitioner = nameof(GetPractitioner);
    public const string GetMyPractitioner = nameof(GetMyPractitioner);
    public const string GetPractitioners = nameof(GetPractitioners);
}