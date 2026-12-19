namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards;

internal static class Routes
{
    public const string CreateMedicalCard = "medical-cards/me";
    public const string GetMyMedicalCard = "medical-cards/me";
    public const string GetMedicalCard = "patients/{patientId:guid}/medical-card";
    public const string SetBloodType = "patients/{patientId:guid}/medical-card/blood-type";
    public const string RecordAllergy = "patients/{patientId:guid}/medical-card/allergies";
    public const string UpdateAllergyReaction = "patients/{patientId:guid}/medical-card/allergies/{allergyId:guid}/reaction";
    public const string ResolveAllergy = "patients/{patientId:guid}/medical-card/allergies/{allergyId:guid}/resolve";
    public const string ReactivateAllergy = "patients/{patientId:guid}/medical-card/allergies/{allergyId:guid}/reactivate";
    public const string MarkAllergyAsEnteredInError = "patients/{patientId:guid}/medical-card/allergies/{allergyId:guid}/entered-in-error";
    public const string RecordVaccination = "patients/{patientId:guid}/medical-card/vaccinations";
    public const string MarkVaccinationAsEnteredInError = "patients/{patientId:guid}/medical-card/vaccinations/{vaccinationId:guid}/entered-in-error";
    public const string GrantAccess = "medical-cards/me/access-grants";
    public const string RevokeAccess = "medical-cards/me/access-grants/{accessGrantId:guid}";
    public const string GrantEmergencyAccess = "patients/{patientId:guid}/medical-card/emergency-access";
}