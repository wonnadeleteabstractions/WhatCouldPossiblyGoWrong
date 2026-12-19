namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;

/// <summary>
///     Defines clinical API endpoint names.
/// </summary>
public static class EndpointName
{
    public const string CreateMedicalCard = nameof(CreateMedicalCard);
    public const string GetMyMedicalCard = nameof(GetMyMedicalCard);
    public const string GetMedicalCard = nameof(GetMedicalCard);
    public const string SetBloodType = nameof(SetBloodType);
    public const string RecordAllergy = nameof(RecordAllergy);
    public const string UpdateAllergyReaction = nameof(UpdateAllergyReaction);
    public const string ResolveAllergy = nameof(ResolveAllergy);
    public const string ReactivateAllergy = nameof(ReactivateAllergy);
    public const string MarkAllergyAsEnteredInError = nameof(MarkAllergyAsEnteredInError);
    public const string RecordVaccination = nameof(RecordVaccination);
    public const string MarkVaccinationAsEnteredInError = nameof(MarkVaccinationAsEnteredInError);
    public const string GrantAccess = nameof(GrantAccess);
    public const string RevokeAccess = nameof(RevokeAccess);
    public const string GrantEmergencyAccess = nameof(GrantEmergencyAccess);
    public const string IssueReferral = nameof(IssueReferral);
    public const string GetReferral = nameof(GetReferral);
    public const string GetPatientReferrals = nameof(GetPatientReferrals);
    public const string CancelReferral = nameof(CancelReferral);
    public const string StartEncounter = nameof(StartEncounter);
    public const string GetEncounter = nameof(GetEncounter);
    public const string GetPatientEncounters = nameof(GetPatientEncounters);
    public const string GetDoctorEncounters = nameof(GetDoctorEncounters);
    public const string NameCase = nameof(NameCase);
    public const string RecordComplaints = nameof(RecordComplaints);
    public const string RecordNotes = nameof(RecordNotes);
    public const string RecordVitals = nameof(RecordVitals);
    public const string AddDiagnosis = nameof(AddDiagnosis);
    public const string MarkDiagnosisAsPrimary = nameof(MarkDiagnosisAsPrimary);
    public const string ConfirmDiagnosis = nameof(ConfirmDiagnosis);
    public const string RefuteDiagnosis = nameof(RefuteDiagnosis);
    public const string FinishEncounter = nameof(FinishEncounter);
    public const string MarkEncounterAsEnteredInError = nameof(MarkEncounterAsEnteredInError);
}