namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities;

internal static class Routes
{
    public const string RegisterFacility = "facilities";
    public const string RenameFacility = "facilities/{facilityId:guid}/name";
    public const string RelocateFacility = "facilities/{facilityId:guid}/address";
    public const string ChangeFacilityContacts = "facilities/{facilityId:guid}/contacts";
    public const string RenewFacilityLicense = "facilities/{facilityId:guid}/license";
    public const string SuspendFacility = "facilities/{facilityId:guid}/suspend";
    public const string ResumeFacility = "facilities/{facilityId:guid}/resume";
    public const string CloseFacility = "facilities/{facilityId:guid}/close";
    public const string GetFacility = "facilities/{facilityId:guid}";
    public const string GetFacilities = "facilities";
    public const string GetFacilityPractitioners = "facilities/{facilityId:guid}/practitioners";
}