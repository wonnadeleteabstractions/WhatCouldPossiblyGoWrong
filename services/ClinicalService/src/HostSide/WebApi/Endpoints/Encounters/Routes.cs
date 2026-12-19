namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters;

internal static class Routes
{
    public const string StartEncounter = "encounters";
    public const string GetEncounter = "encounters/{encounterId:guid}";
    public const string GetPatientEncounters = "patients/{patientId:guid}/encounters";
    public const string GetDoctorEncounters = "encounters";
    public const string NameCase = "encounters/{encounterId:guid}/case-name";
    public const string RecordComplaints = "encounters/{encounterId:guid}/complaints";
    public const string RecordNotes = "encounters/{encounterId:guid}/notes";
    public const string RecordVitals = "encounters/{encounterId:guid}/vitals";
    public const string AddDiagnosis = "encounters/{encounterId:guid}/diagnoses";
    public const string MarkDiagnosisAsPrimary = "encounters/{encounterId:guid}/diagnoses/{diagnosisId:guid}/primary";
    public const string ConfirmDiagnosis = "encounters/{encounterId:guid}/diagnoses/{diagnosisId:guid}/confirm";
    public const string RefuteDiagnosis = "encounters/{encounterId:guid}/diagnoses/{diagnosisId:guid}/refute";
    public const string FinishEncounter = "encounters/{encounterId:guid}/finish";
    public const string MarkEncounterAsEnteredInError = "encounters/{encounterId:guid}/entered-in-error";
}