namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals;

internal static class Routes
{
    public const string IssueReferral = "patients/{patientId:guid}/referrals";
    public const string GetReferral = "referrals/{referralId:guid}";
    public const string GetPatientReferrals = "patients/{patientId:guid}/referrals";
    public const string CancelReferral = "referrals/{referralId:guid}/cancel";
}