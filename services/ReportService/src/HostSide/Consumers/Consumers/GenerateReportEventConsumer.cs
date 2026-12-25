using MassTransit;
using MediatR;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.FailReport;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.GenerateReport;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Events;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Options;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.Consumers.Consumers;

/// <summary>
///     Renders requested PDF reports in the background.
/// </summary>
public sealed class GenerateReportEventConsumer(
    ISender sender,
    IConfiguration configuration,
    ILogger<GenerateReportEventConsumer> logger) : IEventConsumer<GenerateReportEvent>
{
    private const string RetryLimitKey = $"{RabbitMqOptions.SectionName}:{nameof(RabbitMqOptions.RetryLimit)}";

    private readonly int _retryLimit = configuration.GetValue(RetryLimitKey, new RabbitMqOptions().RetryLimit);

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<GenerateReportEvent> context)
    {
        var exportId = context.Message.ExportId;

        try
        {
            await sender.Send(
                new GenerateReportCommand(exportId),
                context.CancellationToken);
        }
        catch (Exception exception) when (context.GetRetryAttempt() >= _retryLimit
                                          && !context.CancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception,
                "Report export {ExportId}: generation failed after {Attempts} attempts",
                exportId, context.GetRetryAttempt() + 1);

            await sender.Send(
                new FailReportCommand(exportId, "The report could not be generated. Please try again later."),
                context.CancellationToken);
        }
    }
}