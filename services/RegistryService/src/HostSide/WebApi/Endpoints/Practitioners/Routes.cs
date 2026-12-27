namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners;

internal static class Routes
{
    public const string RegisterPractitioner = "practitioners";
    public const string RenamePractitioner = "practitioners/{practitionerId:guid}/name";
    public const string RenewPractitionerLicense = "practitioners/{practitionerId:guid}/license";
    public const string AddSpeciality = "practitioners/{practitionerId:guid}/specialities";
    public const string RemoveSpeciality = "practitioners/{practitionerId:guid}/specialities/{speciality}";
    public const string DeactivatePractitioner = "practitioners/{practitionerId:guid}/deactivate";
    public const string ActivatePractitioner = "practitioners/{practitionerId:guid}/activate";
    public const string EmployPractitioner = "practitioners/{practitionerId:guid}/employments";
    public const string ChangeJobTitle = "practitioners/{practitionerId:guid}/employments/{employmentId:guid}/job-title";
    public const string EndEmployment = "practitioners/{practitionerId:guid}/employments/{employmentId:guid}/end";
    public const string GetPractitioner = "practitioners/{practitionerId:guid}";
    public const string GetMyPractitioner = "practitioners/me";
    public const string GetPractitioners = "practitioners";
}