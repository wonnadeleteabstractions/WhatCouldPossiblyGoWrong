using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeFacilityContacts;

/// <summary>
///     Command to change the contact details of a facility.
/// </summary>
public sealed record ChangeFacilityContactsCommand(
    Guid FacilityId,
    string PhoneNumber,
    string? Email) : ICommand<FacilityResponse>;