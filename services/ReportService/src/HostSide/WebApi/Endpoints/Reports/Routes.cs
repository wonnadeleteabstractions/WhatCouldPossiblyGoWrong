namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Endpoints.Reports;

internal static class Routes
{
    public const string RequestReport = "patients/{patientId:guid}/reports";
    public const string GetReport = "reports/{exportId:guid}";
}